using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SpaceShooter.Core
{
    public enum Sfx { Fire, EnemyFire, Explosion, Hit, PowerUp, Wave, Win, Lose }

    /// <summary>
    /// Generates all sound effects in code (no asset files), writes them to a temp folder and plays
    /// them through Windows MCI. Each effect has a small pool of "channels" so sounds can overlap.
    /// </summary>
    public static class SoundManager
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder returnValue, int returnLength, IntPtr callback);

        private const int Rate = 22050;
        private static readonly Dictionary<Sfx, string[]> channels = new Dictionary<Sfx, string[]>();
        private static readonly Dictionary<Sfx, int> next = new Dictionary<Sfx, int>();
        private static string folder;

        public static bool Enabled { get; private set; }
        public static bool Muted { get; set; }

        public static void Init()
        {
            try
            {
                folder = Path.Combine(Path.GetTempPath(), "SpaceShooterSfx_" + System.Diagnostics.Process.GetCurrentProcess().Id);
                Directory.CreateDirectory(folder);

                Register(Sfx.Fire, Sweep(950, 280, 0.13, 1, 0.22), 4);
                Register(Sfx.EnemyFire, Sweep(320, 140, 0.16, 2, 0.20), 3);
                Register(Sfx.Explosion, Noise(0.55, 0.65), 4);
                Register(Sfx.Hit, Mix(Sweep(220, 70, 0.22, 1, 0.45), Noise(0.22, 0.35)), 2);
                Register(Sfx.PowerUp, Concat(Sweep(600, 600, 0.07, 0, 0.35), Sweep(800, 800, 0.07, 0, 0.35), Sweep(1050, 1050, 0.14, 0, 0.35)), 2);
                Register(Sfx.Wave, Sweep(280, 760, 0.35, 1, 0.25), 1);
                Register(Sfx.Win, Concat(Sweep(523, 523, 0.14, 0, 0.4), Sweep(659, 659, 0.14, 0, 0.4),
                                         Sweep(784, 784, 0.14, 0, 0.4), Sweep(1047, 1047, 0.45, 0, 0.4)), 1);
                Register(Sfx.Lose, Concat(Sweep(400, 300, 0.25, 1, 0.35), Sweep(300, 200, 0.25, 1, 0.35),
                                          Sweep(200, 90, 0.6, 1, 0.35)), 1);
                Enabled = true;
            }
            catch
            {
                Enabled = false;      // game still works without sound
            }
        }

        public static void Play(Sfx sfx)
        {
            if (!Enabled || Muted) return;
            try
            {
                string[] pool = channels[sfx];
                int i = next[sfx];
                next[sfx] = (i + 1) % pool.Length;
                mciSendString("seek " + pool[i] + " to start", null, 0, IntPtr.Zero);
                mciSendString("play " + pool[i], null, 0, IntPtr.Zero);
            }
            catch { }
        }

        public static void Shutdown()
        {
            if (!Enabled) return;
            Enabled = false;
            try
            {
                foreach (var pool in channels.Values)
                    foreach (var alias in pool)
                        mciSendString("close " + alias, null, 0, IntPtr.Zero);
                Directory.Delete(folder, true);
            }
            catch { }
        }

        // ---------- registration ----------
        private static void Register(Sfx sfx, short[] samples, int poolSize)
        {
            string path = Path.Combine(folder, sfx + ".wav");
            File.WriteAllBytes(path, ToWav(samples));
            var pool = new string[poolSize];
            for (int i = 0; i < poolSize; i++)
            {
                pool[i] = "sfx_" + sfx + "_" + i;
                mciSendString("open \"" + path + "\" type waveaudio alias " + pool[i], null, 0, IntPtr.Zero);
            }
            channels[sfx] = pool;
            next[sfx] = 0;
        }

        // ---------- tiny synthesizer ----------
        // shape: 0 = sine, 1 = square, 2 = saw
        private static short[] Sweep(double f0, double f1, double dur, int shape, double vol)
        {
            int n = (int)(Rate * dur);
            var data = new short[n];
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double p = i / (double)n;
                double freq = f0 + (f1 - f0) * p;
                phase += 2 * Math.PI * freq / Rate;
                double v;
                if (shape == 0) v = Math.Sin(phase);
                else if (shape == 1) v = Math.Sin(phase) >= 0 ? 1 : -1;
                else { double c = phase / (2 * Math.PI); v = 2 * (c - Math.Floor(c + 0.5)); }
                double env = Math.Min(1.0, i / 120.0) * Math.Pow(1 - p, 1.5);
                data[i] = (short)(v * env * vol * short.MaxValue);
            }
            return data;
        }

        private static short[] Noise(double dur, double vol)
        {
            int n = (int)(Rate * dur);
            var data = new short[n];
            var rnd = new Random(7);
            double last = 0;
            for (int i = 0; i < n; i++)
            {
                double p = i / (double)n;
                double x = rnd.NextDouble() * 2 - 1;
                last += 0.18 * (x - last);                 // low-pass => rumble
                double env = Math.Pow(1 - p, 2);
                data[i] = (short)(last * 3.0 * env * vol * short.MaxValue);
            }
            return data;
        }

        private static short[] Mix(short[] a, short[] b)
        {
            int n = Math.Max(a.Length, b.Length);
            var r = new short[n];
            for (int i = 0; i < n; i++)
            {
                int s = (i < a.Length ? a[i] : 0) + (i < b.Length ? b[i] : 0);
                r[i] = (short)Math.Max(short.MinValue, Math.Min(short.MaxValue, s));
            }
            return r;
        }

        private static short[] Concat(params short[][] parts)
        {
            int total = 0;
            foreach (var p in parts) total += p.Length;
            var r = new short[total];
            int pos = 0;
            foreach (var p in parts) { Array.Copy(p, 0, r, pos, p.Length); pos += p.Length; }
            return r;
        }

        private static byte[] ToWav(short[] samples)
        {
            using (var ms = new MemoryStream())
            using (var w = new BinaryWriter(ms))
            {
                int dataLen = samples.Length * 2;
                w.Write(Encoding.ASCII.GetBytes("RIFF"));
                w.Write(36 + dataLen);
                w.Write(Encoding.ASCII.GetBytes("WAVE"));
                w.Write(Encoding.ASCII.GetBytes("fmt "));
                w.Write(16);
                w.Write((short)1);          // PCM
                w.Write((short)1);          // mono
                w.Write(Rate);
                w.Write(Rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(Encoding.ASCII.GetBytes("data"));
                w.Write(dataLen);
                foreach (short s in samples) w.Write(s);
                w.Flush();
                return ms.ToArray();
            }
        }

    }
}
