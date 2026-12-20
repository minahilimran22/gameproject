using System.Drawing;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public enum EnemyType
    {
        Black,
        Blue
    }

    public class Enemy : GameObject, IMovable
    {
        public EnemyType Type;
        public int Hp;

        private int direction;
        private int speed;
        private int fireDelay;
        private int fireTimer;
        private int screenWidth;

        public Enemy(EnemyType type, Image img, int left, int top, int direction, int speed, int fireDelay, int hp, int screenWidth)
        {
            Type = type;
            this.direction = direction;
            this.speed = speed;
            this.fireDelay = fireDelay;
            this.screenWidth = screenWidth;
            Hp = hp;
            fireTimer = fireDelay + left % 30;
            Box = MakePictureBox(img, img.Width, img.Height, left, top);
        }

        public void Move()
        {
            Box.Left = Box.Left + direction * speed;
            if (Box.Right >= screenWidth)
            {
                Box.Left = screenWidth - Box.Width;
                direction = -1;
            }
            if (Box.Left <= 2)
            {
                Box.Left = 2;
                direction = 1;
            }
        }

        public override void Update()
        {
            Move();
            fireTimer--;
        }

        public bool ReadyToFire()
        {
            if (fireTimer <= 0)
            {
                fireTimer = fireDelay;
                return true;
            }
            return false;
        }

        public bool Hit()
        {
            Hp--;
            if (Hp <= 0)
            {
                Destroy();
                return true;
            }
            return false;
        }
    }
}
