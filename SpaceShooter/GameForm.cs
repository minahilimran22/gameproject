using System;
using System.Drawing;
using System.Windows.Forms;
using SpaceShooter.Core;

namespace SpaceShooter
{
    /// <summary>WinForms UI + game loop (Timer.Tick).</summary>
    public class GameForm : Form
    {
        private readonly Timer timeGameLoop;
        private readonly InputState input = new InputState();
        private readonly Game game;
        private bool ending;

        public GameForm()
        {
            Text = "Space Shooter";
            ClientSize = new Size(900, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            // double buffering removes jitter / flicker
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            SoundManager.Init();
            FormClosed += (s, e) => SoundManager.Shutdown();
            game = new Game(ClientSize.Width, ClientSize.Height, input);

            timeGameLoop = new Timer { Interval = 16 };      // ~60 FPS
            timeGameLoop.Tick += TimeGameLoop_Tick;
            timeGameLoop.Start();
        }

        private void TimeGameLoop_Tick(object sender, EventArgs e)
        {
            game.Update();
            Refresh();

            if (game.State != GameState.Playing && !ending)
            {
                ending = true;
                timeGameLoop.Stop();
                ShowGameEnd();
            }
        }

        private void ShowGameEnd()
        {
            bool won = game.State == GameState.Won;
            using (var snapshot = new Bitmap(ClientSize.Width, ClientSize.Height))
            {
                using (var g = Graphics.FromImage(snapshot)) game.Draw(g);
                using (var end = new frmGameEnd(snapshot, won, game.Score))
                {
                    DialogResult result = end.ShowDialog(this);
                    if (result == DialogResult.No)           // Restart
                    {
                        game.Restart();
                        input.Clear();
                        ending = false;
                        timeGameLoop.Start();
                    }
                    else Close();                             // Exit
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            game.Draw(e.Graphics);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            input.KeyDown(e.KeyCode);
            if (e.KeyCode == Keys.M) SoundManager.Muted = !SoundManager.Muted;
            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape) game.Paused = !game.Paused;
            e.Handled = true;
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            input.KeyUp(e.KeyCode);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            input.Clear();
        }
    }
}
