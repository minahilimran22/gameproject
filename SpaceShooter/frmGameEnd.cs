using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooter
{
    /// <summary>Game over / win dialog. DialogResult.Yes = Exit, DialogResult.No = Restart.</summary>
    public class frmGameEnd : Form
    {
        private readonly bool won;
        private readonly int score;

        public frmGameEnd(Image backgroundScreen, bool won, int score)
        {
            this.won = won;
            this.score = score;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = backgroundScreen.Size;
            BackgroundImage = backgroundScreen;
            DoubleBuffered = true;

            var cmdExit = MakeButton("Exit", Color.FromArgb(255, 128, 128));
            cmdExit.Location = new Point(ClientSize.Width / 2 - 200, (int)(ClientSize.Height * 0.68));
            cmdExit.Click += cmdExit_Click;

            var cmdRestart = MakeButton("Restart", Color.CornflowerBlue);
            cmdRestart.Location = new Point(ClientSize.Width / 2 + 40, (int)(ClientSize.Height * 0.68));
            cmdRestart.Click += cmdRestart_Click;

            Controls.Add(cmdExit);
            Controls.Add(cmdRestart);
            AcceptButton = cmdRestart;
            CancelButton = cmdExit;
        }

        private static Button MakeButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(160, 54),
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 16, FontStyle.Bold)
            };
        }

        private void cmdExit_Click(object sender, EventArgs e) { DialogResult = DialogResult.Yes; }
        private void cmdRestart_Click(object sender, EventArgs e) { DialogResult = DialogResult.No; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var dim = new SolidBrush(Color.FromArgb(170, 0, 8, 20)))
                g.FillRectangle(dim, 0, 0, Width, Height);

            string line1 = won ? "YOU" : "GAME";
            string line2 = won ? "WIN!" : "OVER";
            Color c1 = won ? Color.Cyan : Color.Cyan;
            Color c2 = won ? Color.LimeGreen : Color.DeepPink;

            using (var f = new Font("Consolas", 72, FontStyle.Bold))
            {
                DrawCentered(g, line1, f, c1, Height * 0.12f);
                DrawCentered(g, line2, f, c2, Height * 0.12f + 95);
            }
            using (var f = new Font("Consolas", 24, FontStyle.Bold))
                DrawCentered(g, "Final Score: " + score, f, Color.White, Height * 0.55f);
        }

        private void DrawCentered(Graphics g, string text, Font f, Color c, float y)
        {
            SizeF sz = g.MeasureString(text, f);
            using (var b = new SolidBrush(c))
                g.DrawString(text, f, b, (Width - sz.Width) / 2, y);
        }
    }
}
