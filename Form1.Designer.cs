namespace SpaceShooter
{
    partial class Form1
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pbPlayerShip = new System.Windows.Forms.PictureBox();
            this.pbPlayerHealth = new System.Windows.Forms.ProgressBar();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblWave = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.timeGameLoop = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerShip)).BeginInit();
            this.SuspendLayout();
            // 
            // pbPlayerShip
            // 
            this.pbPlayerShip.BackColor = System.Drawing.Color.Transparent;
            this.pbPlayerShip.Image = global::SpaceShooter.Properties.Resources.playerShip1_blue;
            this.pbPlayerShip.Location = new System.Drawing.Point(420, 500);
            this.pbPlayerShip.Name = "pbPlayerShip";
            this.pbPlayerShip.Size = new System.Drawing.Size(60, 60);
            this.pbPlayerShip.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPlayerShip.TabIndex = 0;
            this.pbPlayerShip.TabStop = false;
            // 
            // pbPlayerHealth
            // 
            this.pbPlayerHealth.Location = new System.Drawing.Point(420, 562);
            this.pbPlayerHealth.Name = "pbPlayerHealth";
            this.pbPlayerHealth.Size = new System.Drawing.Size(60, 10);
            this.pbPlayerHealth.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.pbPlayerHealth.TabIndex = 1;
            this.pbPlayerHealth.Value = 100;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(10, 8);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(98, 22);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "Score: 0";
            // 
            // lblWave
            // 
            this.lblWave.BackColor = System.Drawing.Color.Transparent;
            this.lblWave.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblWave.ForeColor = System.Drawing.Color.Gold;
            this.lblWave.Location = new System.Drawing.Point(300, 8);
            this.lblWave.Name = "lblWave";
            this.lblWave.Size = new System.Drawing.Size(300, 24);
            this.lblWave.TabIndex = 3;
            this.lblWave.Text = "Wave 1/3";
            this.lblWave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHint.ForeColor = System.Drawing.Color.LightGray;
            this.lblHint.Location = new System.Drawing.Point(10, 626);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(280, 15);
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "[M] Sound: ON   [P] Pause";
            // 
            // timeGameLoop
            // 
            this.timeGameLoop.Interval = 20;
            this.timeGameLoop.Tick += new System.EventHandler(this.timeGameLoop_Tick);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::SpaceShooter.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblWave);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.pbPlayerHealth);
            this.Controls.Add(this.pbPlayerShip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Space Shooter";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerShip)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbPlayerShip;
        private System.Windows.Forms.ProgressBar pbPlayerHealth;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblWave;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Timer timeGameLoop;
    }
}
