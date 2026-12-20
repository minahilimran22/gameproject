using System.Drawing;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public class Bullet : GameObject, IMovable
    {
        private int speed;
        private int screenHeight;

        public Bullet(Image img, int centerX, int top, int speed, int screenHeight)
        {
            this.speed = speed;
            this.screenHeight = screenHeight;
            Box = MakePictureBox(img, img.Width, img.Height, centerX - img.Width / 2, top);
        }

        public void Move()
        {
            Box.Top = Box.Top + speed;
        }

        public override void Update()
        {
            Move();
            if (Box.Bottom < 0 || Box.Top > screenHeight)
            {
                Destroy();
            }
        }
    }
}
