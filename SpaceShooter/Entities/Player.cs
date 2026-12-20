using System;
using System.Drawing;
using System.Windows.Forms;
using SpaceShooter.Core;
using SpaceShooter.Extensions;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public class Player : GameObject, IMovable
    {
        public const int MaxHealth = 100;
        public int Health { get; private set; }
        private float speed = 7f;
        private int cooldown;
        private int invincibleTicks;
        private int rapidTicks;
        private int anim;

        public Player(float x, float y)
        {
            X = x; Y = y; Width = 60; Height = 60;
            Health = MaxHealth;
        }

        public override Rectangle Bounds
        {
            get { return new Rectangle((int)X + 8, (int)Y + 6, Width - 16, Height - 12); }
        }

        public void Move()
        {
            var input = Game.Input;
            if (input.IsDown(Keys.Left, Keys.A)) X -= speed;
            if (input.IsDown(Keys.Right, Keys.D)) X += speed;
            if (input.IsDown(Keys.Up, Keys.W)) Y -= speed;
            if (input.IsDown(Keys.Down, Keys.S)) Y += speed;

            X = Math.Max(0, Math.Min(Game.Width - Width, X));
            Y = Math.Max(Game.Height * 0.55f, Math.Min(Game.Height - Height - 16, Y));
        }

        public override void Update()
        {
            anim++;
            Move();
            if (cooldown > 0) cooldown--;
            if (invincibleTicks > 0) invincibleTicks--;
            if (rapidTicks > 0) rapidTicks--;

            if (Game.Input.IsDown(Keys.Space) && cooldown == 0)
            {
                Fire();
                cooldown = rapidTicks > 0 ? 7 : 14;
            }
        }

        private void Fire()
        {
            SoundManager.Play(Sfx.Fire);
            if (rapidTicks > 0)
            {
                Game.Add(new Bullet(CenterX - 16, Y, BulletOwner.Player));
                Game.Add(new Bullet(CenterX + 10, Y, BulletOwner.Player));
            }
            else
            {
                Game.Add(new Bullet(CenterX - 3, Y, BulletOwner.Player));
            }
        }

        public void Heal(int amount) { Health = Math.Min(MaxHealth, Health + amount); }
        public void ActivateRapidFire(int ticks) { rapidTicks = ticks; }

        public void TakeDamage(int amount)
        {
            if (invincibleTicks > 0 || !IsAlive) return;
            Health -= amount;
            SoundManager.Play(Sfx.Hit);
            invincibleTicks = 30;
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
                Game.Add(new Explosion(CenterX, CenterY, 110));
            }
        }

        public override void OnCollision(ICollidable other)
        {
            var b = other as Bullet;
            if (b != null && b.Owner == BulletOwner.Enemy) TakeDamage(b.Damage);
            else if (other is Enemy) TakeDamage(20);
            // Meteor and PowerUp handle themselves
        }

        public override void Draw(Graphics g)
        {
            if (invincibleTicks > 0 && (invincibleTicks / 3) % 2 == 0) { DrawHealthBar(g); return; }

            float cx = CenterX;
            float flick = (anim % 6 < 3) ? 12 : 18;
            using (var fb = new SolidBrush(Color.FromArgb(220, 255, 160, 30)))
                g.FillPolygon(fb, new[] { new PointF(cx - 8, Y + Height - 10), new PointF(cx + 8, Y + Height - 10), new PointF(cx, Y + Height - 10 + flick) });

            using (var wing = new SolidBrush(Color.LightSteelBlue))
                g.FillPolygon(wing, new[] {
                    new PointF(X, Y + Height - 8), new PointF(cx - 8, Y + 22), new PointF(cx + 8, Y + 22),
                    new PointF(X + Width, Y + Height - 8), new PointF(cx + 8, Y + Height - 14), new PointF(cx - 8, Y + Height - 14) });
            g.FillRectangle(Brushes.DeepSkyBlue, X, Y + Height - 22, 6, 16);
            g.FillRectangle(Brushes.DeepSkyBlue, X + Width - 6, Y + Height - 22, 6, 16);
            g.FillRectangle(Brushes.Gold, X + 10, Y + Height - 20, 10, 5);
            g.FillRectangle(Brushes.Gold, X + Width - 20, Y + Height - 20, 10, 5);

            using (var body = new SolidBrush(Color.DeepSkyBlue))
                g.FillPolygon(body, new[] {
                    new PointF(cx, Y), new PointF(cx + 10, Y + 30), new PointF(cx + 10, Y + Height - 8),
                    new PointF(cx - 10, Y + Height - 8), new PointF(cx - 10, Y + 30) });
            using (var cockpit = new SolidBrush(Color.FromArgb(70, 50, 90)))
                g.FillEllipse(cockpit, cx - 5, Y + 20, 10, 16);

            if (rapidTicks > 0)
                using (var p = new Pen(Color.Orange, 2)) g.DrawEllipse(p, X - 2, Y - 2, Width + 4, Height + 4);

            DrawHealthBar(g);
        }

        private void DrawHealthBar(Graphics g)
        {
            var r = new RectangleF(X, Y + Height + 4, Width, 6);
            g.FillRectangle(Brushes.DimGray, r.X, r.Y, r.Width, r.Height);
            Brush hb = Health > 50 ? Brushes.LimeGreen : (Health > 25 ? Brushes.Orange : Brushes.Red);
            g.FillRectangle(hb, r.X, r.Y, r.Width * Health / MaxHealth, r.Height);
        }
    }
}
