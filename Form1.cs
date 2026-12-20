using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SpaceShooter.Entities;
using SpaceShooter.Properties;

namespace SpaceShooter
{
    public partial class Form1 : Form
    {
        Player player;
        List<Enemy> enemies = new List<Enemy>();
        List<Bullet> playerFires = new List<Bullet>();
        List<Bullet> enemyFires = new List<Bullet>();
        List<Meteor> meteorsList = new List<Meteor>();
        List<Explosion> explosions = new List<Explosion>();
        Random rand = new Random();

        int score = 0;
        int wave = 0;
        int totalWaves = 3;
        int meteorTimer = 0;
        int meteorDelay = 80;
        bool paused = false;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Sound.LoadAll();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            player = new Player(pbPlayerShip, pbPlayerHealth, this);
            Restart();
        }

        private void Restart()
        {
            timeGameLoop.Enabled = false;

            RemoveAll(enemies);
            RemoveAll(playerFires);
            RemoveAll(enemyFires);
            RemoveAll(meteorsList);
            RemoveAll(explosions);

            score = 0;
            wave = 0;
            meteorTimer = 0;
            meteorDelay = 80;
            paused = false;

            player.Reset();
            StartNextWave();
            UpdateLabels();
            timeGameLoop.Enabled = true;
        }

        private void StartNextWave()
        {
            wave++;
            if (wave > 1)
            {
                Sound.Play("wave");
            }

            int count = wave * 2;
            int perRow = 3;
            int inRow = Math.Min(perRow, count);

            for (int i = 0; i < count; i++)
            {
                int row = i / perRow;
                int col = i % perRow;
                bool isBlack = i % 2 == 0;

                Image img = Resources.enemyBlue;
                EnemyType type = EnemyType.Blue;
                int direction = -1;
                int hp = 1;
                int fireDelay = 100 - wave * 15;

                if (isBlack)
                {
                    img = Resources.enemyBlack;
                    type = EnemyType.Black;
                    direction = 1;
                    fireDelay = fireDelay - 10;
                }
                else if (wave >= 2)
                {
                    hp = 2;
                }

                int left = ClientSize.Width / (inRow + 1) * (col + 1) - img.Width / 2;
                int top = 50 + row * 70;
                int speed = 2 + wave;

                Enemy enemy = new Enemy(type, img, left, top, direction, speed, fireDelay, hp, ClientSize.Width);
                enemies.Add(enemy);
                this.Controls.Add(enemy.Box);
            }
        }

        private void timeGameLoop_Tick(object sender, EventArgs e)
        {
            if (paused)
            {
                return;
            }

            player.Update();
            if (player.CanFire())
            {
                AddBullet(Resources.laserBlue01, pbPlayerShip.Left + pbPlayerShip.Width / 2, pbPlayerShip.Top, -14, playerFires);
                Sound.Play("fire");
            }

            foreach (Enemy enemy in enemies)
            {
                enemy.Update();
                if (enemy.ReadyToFire())
                {
                    Image laser = Resources.enemyLaser01;
                    if (enemy.Type == EnemyType.Black)
                    {
                        laser = Resources.enemyLaser02;
                    }
                    AddBullet(laser, enemy.Box.Left + enemy.Box.Width / 2, enemy.Box.Bottom - 6, 7, enemyFires);
                    Sound.Play("enemyfire");
                }
            }

            foreach (Bullet bullet in playerFires)
            {
                bullet.Update();
            }
            foreach (Bullet bullet in enemyFires)
            {
                bullet.Update();
            }
            foreach (Meteor meteor in meteorsList)
            {
                meteor.Update();
            }
            foreach (Explosion explosion in explosions)
            {
                explosion.Update();
            }

            meteorTimer++;
            if (meteorTimer >= meteorDelay)
            {
                meteorTimer = 0;
                meteorDelay = rand.Next(55, 110) - wave * 8;
                if (meteorDelay < 30)
                {
                    meteorDelay = 30;
                }
                Meteor meteor = new Meteor(Resources.meteorBrown, rand, ClientSize.Width, ClientSize.Height);
                meteorsList.Add(meteor);
                this.Controls.Add(meteor.Box);
            }

            CheckCollisions();

            RemoveDead(enemies);
            RemoveDead(playerFires);
            RemoveDead(enemyFires);
            RemoveDead(meteorsList);
            RemoveDead(explosions);
            UpdateLabels();

            if (!player.IsAlive)
            {
                GameOver(false);
                return;
            }

            if (enemies.Count == 0)
            {
                if (wave >= totalWaves)
                {
                    GameOver(true);
                }
                else
                {
                    StartNextWave();
                }
            }
        }

        private void CheckCollisions()
        {
            foreach (Bullet bullet in enemyFires)
            {
                if (bullet.IsAlive && bullet.Bounds.IntersectsWith(player.Bounds))
                {
                    bullet.Destroy();
                    player.TakeDamage(10);
                }
            }

            foreach (Bullet bullet in playerFires)
            {
                if (!bullet.IsAlive)
                {
                    continue;
                }

                foreach (Meteor meteor in meteorsList)
                {
                    if (meteor.IsAlive && meteor.Bounds.IntersectsWith(bullet.Bounds))
                    {
                        score = score + 5;
                        AddExplosion(meteor.Box);
                        meteor.Destroy();
                        bullet.Destroy();
                        break;
                    }
                }

                if (!bullet.IsAlive)
                {
                    continue;
                }

                foreach (Enemy enemy in enemies)
                {
                    if (enemy.IsAlive && enemy.Bounds.IntersectsWith(bullet.Bounds))
                    {
                        bullet.Destroy();
                        if (enemy.Hit())
                        {
                            score = score + 50;
                            AddExplosion(enemy.Box);
                        }
                        break;
                    }
                }
            }

            foreach (Meteor meteor in meteorsList)
            {
                if (meteor.IsAlive && meteor.Bounds.IntersectsWith(player.Bounds))
                {
                    AddExplosion(meteor.Box);
                    meteor.Destroy();
                    player.TakeDamage(15);
                }
            }

            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsAlive && enemy.Bounds.IntersectsWith(player.Bounds))
                {
                    player.TakeDamage(20);
                }
            }
        }

        private void AddBullet(Image img, int centerX, int top, int speed, List<Bullet> list)
        {
            Bullet bullet = new Bullet(img, centerX, top, speed, ClientSize.Height);
            list.Add(bullet);
            this.Controls.Add(bullet.Box);
        }

        private void AddExplosion(PictureBox source)
        {
            int size = Math.Max(source.Width, source.Height) + 20;
            int centerX = source.Left + source.Width / 2;
            int centerY = source.Top + source.Height / 2;
            Explosion explosion = new Explosion(Resources.explosion, centerX, centerY, size);
            explosions.Add(explosion);
            this.Controls.Add(explosion.Box);
            explosion.Box.BringToFront();
            Sound.Play("explosion");
        }

        private void RemoveDead<T>(List<T> list) where T : GameObject
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].IsAlive)
                {
                    this.Controls.Remove(list[i].Box);
                    list[i].Box.Dispose();
                    list.RemoveAt(i);
                }
            }
        }

        private void RemoveAll<T>(List<T> list) where T : GameObject
        {
            foreach (T item in list)
            {
                this.Controls.Remove(item.Box);
                item.Box.Dispose();
            }
            list.Clear();
        }

        private void UpdateLabels()
        {
            lblScore.Text = "Score: " + score;
            if (paused)
            {
                lblWave.Text = "PAUSED";
            }
            else
            {
                lblWave.Text = "Wave " + wave + "/" + totalWaves;
            }

            string soundText = "ON";
            if (Sound.Muted)
            {
                soundText = "OFF";
            }
            lblHint.Text = "[M] Sound: " + soundText + "   [P] Pause";
        }

        private void GameOver(bool won)
        {
            timeGameLoop.Enabled = false;

            Image screen = Resources.gameOver;
            if (won)
            {
                screen = Resources.youWin;
                Sound.Play("win");
            }
            else
            {
                Sound.Play("lose");
            }

            frmGameEnd end = new frmGameEnd(screen, score);
            DialogResult result = end.ShowDialog();
            end.Dispose();

            if (result == DialogResult.No)
            {
                Restart();
            }
            else
            {
                this.Close();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
            {
                player.GoLeft = true;
            }
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
            {
                player.GoRight = true;
            }
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
            {
                player.GoUp = true;
            }
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
            {
                player.GoDown = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                player.Firing = true;
            }
            if (e.KeyCode == Keys.M)
            {
                Sound.Muted = !Sound.Muted;
                UpdateLabels();
            }
            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape)
            {
                paused = !paused;
                UpdateLabels();
            }
            e.Handled = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
            {
                player.GoLeft = false;
            }
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
            {
                player.GoRight = false;
            }
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
            {
                player.GoUp = false;
            }
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
            {
                player.GoDown = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                player.Firing = false;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Sound.CloseAll();
        }
    }
}
