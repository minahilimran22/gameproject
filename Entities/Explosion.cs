using System.Drawing;

namespace SpaceShooter.Entities
{
    public class Explosion : GameObject
    {
        private int life = 10;

        public Explosion(Image img, int centerX, int centerY, int size)
        {
            Box = MakePictureBox(img, size, size, centerX - size / 2, centerY - size / 2);
        }

        public override Rectangle Bounds
        {
            get { return Rectangle.Empty; }
        }

        public override void Update()
        {
            life--;
            if (life <= 0)
            {
                Destroy();
            }
        }
    }
}
