using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public static class Sound
    {
        [DllImport("winmm.dll")]
        private static extern int mciSendString(string command, StringBuilder buffer, int bufferSize, IntPtr hwnd);

        private static string[] names = { "fire", "enemyfire", "explosion", "hit", "wave", "win", "lose" };
        public static bool Muted = false;

        public static void LoadAll()
        {
            foreach (string name in names)
            {
                string path = Path.Combine(Application.StartupPath, "Sounds", name + ".wav");
                if (File.Exists(path))
                {
                    mciSendString("open \"" + path + "\" type waveaudio alias " + name, null, 0, IntPtr.Zero);
                }
            }
        }

        public static void Play(string name)
        {
            if (Muted)
            {
                return;
            }
            mciSendString("play " + name + " from 0", null, 0, IntPtr.Zero);
        }

        public static void CloseAll()
        {
            foreach (string name in names)
            {
                mciSendString("close " + name, null, 0, IntPtr.Zero);
            }
        }
    }
}
