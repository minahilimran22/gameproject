using System;
using System.Drawing;
using SpaceShooter.Core;
using SpaceShooter.Extensions;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public class Meteor : GameObject, IPhysicsObject
    {
        public float VelocityX { get; set; }
        public float VelocityY { get; set; }
        public float AccelerationY { get; set; }
        public float MaxSpeed { get; set; }

        private float angle;
        private readonly float spin;
        private readonly PointF[] shape;

        public Meteor(Random rand, int screenWidth)
        {
            int size = rand.Next(34, 64);
            Width = Height = size;
            X = rand.Next(0, screenWidth - size);
            Y = -size;
            VelocityY = rand.Next(2, 4);
            VelocityX = (float)(rand.NextDouble() * 2 - 1);
            AccelerationY = 0.02f;
            MaxSpeed = 9f;
            spin = (float)(rand.NextDouble() * 6 - 3);

            int pts = 9;
            shape = new PointF[pts];
            for (int i = 0; i < pts; i++)
            {
                double a = i * 2 * Math.PI / pts;
                double r = size / 2.0 * (0.7 + rand.NextDouble() * 0.3);
                shape[i] = new PointF((float)(Math.Cos(a) * r), (float)(Math.Sin(a) * r));
            }
        }

        public override Rectangle Bounds
        {
            get
            {
                int inset = Width / 6;
                return new Rectangle((int)X + inset, (int)Y + inset, Width - 2 * inset, Height - 2 * inset);
            }
        }

        public override void Update()
        {
            angle += spin;
            if (Y > Game.Height + 10 || X < -Width * 2 || X > Game.Width + Width * 2) IsAlive = false;
        }

        public override void OnCollision(ICollidable other)
        {
            var b = other as Bullet;
            if (b != null && b.Owner == BulletOwner.Player)
            {
                Game.AddScore(5);                       // +5 per slide requirement
                Game.TrySpawnPowerUp(CenterX, CenterY, 0.10);
                Explode();
            }
            else if (other is Player)
            {
                ((Player)other).TakeDamage(15);
                Explode();
            }
        }

        private void Explode()
        {
            IsAlive = false;
            Game.Add(new Explosion(CenterX, CenterY, Width * 1.4f));
        }

        public override void Draw(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(CenterX, CenterY);
            g.RotateTransform(angle);
            using (var b = new SolidBrush(Color.FromArgb(139, 90, 60))) g.FillPolygon(b, shape);
            using (var p = new Pen(Color.FromArgb(90, 55, 35), 2)) g.DrawPolygon(p, shape);
            using (var c = new SolidBrush(Color.FromArgb(110, 70, 45)))
            {
                g.FillEllipse(c, -Width / 6f, -Height / 6f, Width / 4f, Height / 4f);
                g.FillEllipse(c, Width / 12f, Height / 8f, Width / 6f, Height / 6f);
            }
            g.Restore(state);
        }
    }
}
