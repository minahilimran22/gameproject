using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class frmGameEnd : Form
    {
        public frmGameEnd(Image backgroundScreen, int score)
        {
            InitializeComponent();
            this.BackgroundImage = backgroundScreen;
            lblFinalScore.Text = "Final Score: " + score;
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
        }

        private void cmdRestart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
        }
    }
}
