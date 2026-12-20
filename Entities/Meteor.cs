using System;
using System.Drawing;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public class Meteor : GameObject, IMovable
    {
        private float x;
        private float y;
        private float speedX;
        private float speedY;
        private int screenWidth;
        private int screenHeight;

        public Meteor(Image img, Random rand, int screenWidth, int screenHeight)
        {
            this.screenWidth = screenWidth;
            this.screenHeight = screenHeight;
            int size = rand.Next(34, 62);
            x = rand.Next(0, screenWidth - size);
            y = -size;
            speedY = rand.Next(2, 5);
            speedX = (float)(rand.NextDouble() * 2 - 1);
            Box = MakePictureBox(img, size, size, (int)x, (int)y);
        }

        public override Rectangle Bounds
        {
            get
            {
                int gap = Box.Width / 6;
                return new Rectangle(Box.Left + gap, Box.Top + gap, Box.Width - gap * 2, Box.Height - gap * 2);
            }
        }

        public void Move()
        {
            speedY = speedY + 0.03f;
            if (speedY > 9)
            {
                speedY = 9;
            }
            x = x + speedX;
            y = y + speedY;
            Box.Left = (int)x;
            Box.Top = (int)y;
        }

        public override void Update()
        {
            Move();
            if (Box.Top > screenHeight || Box.Right < -50 || Box.Left > screenWidth + 50)
            {
                Destroy();
            }
        }
    }
}
