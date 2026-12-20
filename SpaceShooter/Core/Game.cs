using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using SpaceShooter.Entities;
using SpaceShooter.Extensions;
using SpaceShooter.Systems;

namespace SpaceShooter.Core
{
    public enum GameState { Playing, Won, Lost }

    /// <summary>Owns all game objects, runs systems and manages the lifecycle (start / restart / waves).</summary>
    public class Game
    {
        public const int TotalWaves = 3;

        public int Width { get; private set; }
        public int Height { get; private set; }
        public Random Rand = new Random();
        public InputState Input { get; private set; }
        public Player Player { get; private set; }
        public int Score { get; private set; }
        public int Wave { get; private set; }
        public GameState State { get; private set; }
        public bool Paused;
        public int BannerTicks { get; private set; }

        private readonly List<GameObject> objects = new List<GameObject>();
        private readonly List<GameObject> pending = new List<GameObject>();
        private readonly PhysicsSystem physics = new PhysicsSystem();
        private readonly CollisionSystem collisions = new CollisionSystem();
        private readonly List<Star> stars = new List<Star>();
        private int meteorTimer, meteorDelay;

        private struct Star { public float X, Y, Speed; public int Size; }

        public Game(int width, int height, InputState input)
        {
            Width = width;
            Height = height;
            Input = input;
            for (int i = 0; i < 90; i++)
            {
                stars.Add(new Star
                {
                    X = Rand.Next(width),
                    Y = Rand.Next(height),
                    Speed = 0.5f + (float)Rand.NextDouble() * 2.5f,
                    Size = Rand.Next(1, 4)
                });
            }
            Restart();
        }

        // ---------- lifecycle ----------
        public void Restart()
        {
            objects.Clear();
            pending.Clear();
            Score = 0;
            Wave = 0;
            Paused = false;
            State = GameState.Playing;
            meteorTimer = 0;
            meteorDelay = 90;
            Player = new Player(Width / 2 - 30, Height - 110);
            Add(Player);
            StartNextWave();
        }

        public void Add(GameObject obj)
        {
            obj.Game = this;
            pending.Add(obj);
        }

        public void AddScore(int points) { Score += points; }

        public void TrySpawnPowerUp(float x, float y, double chance)
        {
            if (Rand.NextDouble() > chance) return;
            var type = Rand.Next(2) == 0 ? PowerUpType.Health : PowerUpType.RapidFire;
            Add(new PowerUp(x - 13, y, type));
        }

        private void StartNextWave()
        {
            Wave++;
            BannerTicks = 100;
            if (Wave > 1) SoundManager.Play(Sfx.Wave);
            int count = 2 * Wave;               // 2, 4, 6 enemies
            int perRow = 3;
            int inRow = Math.Min(perRow, count);
            for (int i = 0; i < count; i++)
            {
                int row = i / perRow, col = i % perRow;
                float x = (Width / (float)(inRow + 1)) * (col + 1) - 28;
                float y = 50 + row * 70;
                var type = (i % 2 == 0) ? EnemyType.Black : EnemyType.Blue;
                int hp = (type == EnemyType.Blue && Wave >= 2) ? 2 : 1;
                float speed = 2f + Wave * 0.6f;
                int fireDelay = Math.Max(35, 100 - Wave * 15 - (type == EnemyType.Black ? 10 : 0));
                Add(new Enemy(type, x, y, i % 2 == 0 ? 1 : -1, speed, fireDelay, hp));
            }
        }

        // ---------- update ----------
        public void Update()
        {
            if (Paused) return;
            ScrollStars();
            if (State != GameState.Playing) return;
            if (BannerTicks > 0) BannerTicks--;

            SpawnMeteors();

            for (int i = 0; i < objects.Count; i++)
                if (objects[i].IsAlive) objects[i].Update();

            physics.Step(objects);
            collisions.Resolve(objects);

            objects.AddRange(pending);
            pending.Clear();
            objects.RemoveAll(o => !o.IsAlive);      // frees off-screen / destroyed objects for the GC

            if (!Player.IsAlive) { State = GameState.Lost; SoundManager.Play(Sfx.Lose); return; }

            if (!objects.OfType<Enemy>().Any())
            {
                if (Wave >= TotalWaves) { State = GameState.Won; SoundManager.Play(Sfx.Win); }
                else StartNextWave();
            }
        }

        private void SpawnMeteors()
        {
            if (++meteorTimer < meteorDelay) return;
            meteorTimer = 0;
            meteorDelay = Math.Max(30, Rand.Next(55, 110) - Wave * 8);
            Add(new Meteor(Rand, Width));
        }

        private void ScrollStars()
        {
            for (int i = 0; i < stars.Count; i++)
            {
                var s = stars[i];
                s.Y += s.Speed;
                if (s.Y > Height) { s.Y = 0; s.X = Rand.Next(Width); }
                stars[i] = s;
            }
        }

        // ---------- draw ----------
        public void Draw(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, Width, Height),
                Color.FromArgb(6, 14, 18), Color.FromArgb(32, 66, 102), 90f))
                g.FillRectangle(bg, 0, 0, Width, Height);

            foreach (var s in stars)
                using (var b = new SolidBrush(Color.FromArgb(40 + (int)(s.Speed * 60), Color.White)))
                    g.FillEllipse(b, s.X, s.Y, s.Size, s.Size);

            foreach (var o in objects)
                if (o.IsAlive) o.Draw(g);

            DrawHud(g);
        }

        private void DrawHud(Graphics g)
        {
            using (var f = new Font("Consolas", 14, FontStyle.Bold))
            {
                g.DrawString("Score: " + Score, f, Brushes.White, 10, 8);
                using (var small = new Font("Consolas", 10, FontStyle.Bold))
                    g.DrawString("[M] Sound: " + (SoundManager.Muted || !SoundManager.Enabled ? "OFF" : "ON"), small, Brushes.LightGray, 10, Height - 24);
                string wave = "Wave " + Wave + "/" + TotalWaves;
                SizeF sz = g.MeasureString(wave, f);
                g.DrawString(wave, f, Brushes.Gold, (Width - sz.Width) / 2, 8);

                g.DrawString("HP", f, Brushes.White, Width - 190, 8);
                var bar = new Rectangle(Width - 150, 11, 130, 14);
                g.FillRectangle(Brushes.DimGray, bar);
                float pct = Player.Health / (float)Player.MaxHealth;
                Brush hb = pct > 0.5f ? Brushes.LimeGreen : (pct > 0.25f ? Brushes.Orange : Brushes.Red);
                g.FillRectangle(hb, bar.X, bar.Y, (int)(bar.Width * pct), bar.Height);
                g.DrawRectangle(Pens.White, bar);
            }

            if (BannerTicks > 0 && State == GameState.Playing)
                CenterText(g, "WAVE " + Wave, 44, Color.FromArgb(Math.Min(255, BannerTicks * 6), Color.Gold), Height / 3);
            if (Paused)
                CenterText(g, "PAUSED  (press P)", 36, Color.White, Height / 2 - 30);
        }

        private void CenterText(Graphics g, string text, float size, Color color, float y)
        {
            using (var f = new Font("Consolas", size, FontStyle.Bold))
            using (var b = new SolidBrush(color))
            {
                SizeF sz = g.MeasureString(text, f);
                g.DrawString(text, f, b, (Width - sz.Width) / 2, y);
            }
        }
    }
}
