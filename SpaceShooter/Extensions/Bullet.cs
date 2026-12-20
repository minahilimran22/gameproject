using System.Drawing;
using SpaceShooter.Core;
using SpaceShooter.Entities;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Extensions
{
    public enum BulletOwner { Player, Enemy }

    public class Bullet : GameObject, IMovable
    {
        public BulletOwner Owner { get; private set; }
        public int Damage { get; private set; }
        private readonly float velocityY;

        public Bullet(float x, float y, BulletOwner owner)
        {
            X = x; Y = y; Width = 6; Height = 18;
            Owner = owner;
            velocityY = owner == BulletOwner.Player ? -12f : 7f;
            Damage = owner == BulletOwner.Player ? 1 : 10;
        }

        public void Move() { Y += velocityY; }

        public override void Update()
        {
            Move();
            if (Y < -Height || Y > Game.Height) IsAlive = false;   // leave the screen -> removed
        }

        public override void OnCollision(ICollidable other)
        {
            if (Owner == BulletOwner.Player && (other is Enemy || other is Meteor)) IsAlive = false;
            else if (Owner == BulletOwner.Enemy && other is Player) IsAlive = false;
        }

        public override void Draw(Graphics g)
        {
            Color c = Owner == BulletOwner.Player ? Color.DeepSkyBlue : Color.OrangeRed;
            using (var glow = new SolidBrush(Color.FromArgb(70, c)))
                g.FillRectangle(glow, X - 3, Y - 3, Width + 6, Height + 6);
            using (var core = new SolidBrush(c))
                g.FillRectangle(core, X, Y, Width, Height);
            g.FillRectangle(Brushes.White, X + 2, Y + 2, 2, Height - 4);
        }
    }
}
