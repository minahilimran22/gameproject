using System;
using System.Drawing;
using SpaceShooter.Core;
using SpaceShooter.Extensions;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public enum EnemyType { Black, Blue }

    /// <summary>One class for all enemies: replaces enemyBlack/enemyBlue/moveEnemy() duplication.</summary>
    public class Enemy : GameObject, IMovable
    {
        public EnemyType Type { get; private set; }
        public int Hp { get; private set; }
        private int direction;          // +1 right, -1 left
        private readonly float speed;
        private readonly int fireDelay;
        private int fireTimer;
        private int flash;

        public Enemy(EnemyType type, float x, float y, int direction, float speed, int fireDelay, int hp)
        {
            Type = type; X = x; Y = y; Width = 56; Height = 50;
            this.direction = direction; this.speed = speed; this.fireDelay = fireDelay; Hp = hp;
            fireTimer = fireDelay;
        }

        public void Move()
        {
            X += direction * speed;
            if (X + Width >= Game.Width) { X = Game.Width - Width; direction = -1; }
            if (X <= 0) { X = 0; direction = 1; }
        }

        public override void Update()
        {
            Move();
            if (flash > 0) flash--;
            if (--fireTimer <= 0)
            {
                Game.Add(new Bullet(CenterX - 3, Y + Height, BulletOwner.Enemy));
                SoundManager.Play(Sfx.EnemyFire);
                fireTimer = fireDelay + Game.Rand.Next(-10, 25);
            }
        }

        public override void OnCollision(ICollidable other)
        {
            var b = other as Bullet;
            if (b == null || b.Owner != BulletOwner.Player) return;
            Hp -= b.Damage;
            flash = 4;
            if (Hp <= 0) Die();
        }

        private void Die()
        {
            IsAlive = false;
            Game.AddScore(50);
            Game.Add(new Explosion(CenterX, CenterY, 80));
            Game.TrySpawnPowerUp(CenterX, CenterY, 0.20);
        }

        public override void Draw(Graphics g)
        {
            Color main = Type == EnemyType.Black ? Color.FromArgb(60, 60, 70) : Color.SteelBlue;
            Color accent = Type == EnemyType.Black ? Color.Crimson : Color.Cyan;
            if (flash > 0) main = Color.White;
            float cx = CenterX;

            using (var wing = new SolidBrush(main))
                g.FillPolygon(wing, new[] {
                    new PointF(X, Y + 2), new PointF(cx - 10, Y + 12), new PointF(cx + 10, Y + 12), new PointF(X + Width, Y + 2),
                    new PointF(cx + 12, Y + Height - 26), new PointF(cx - 12, Y + Height - 26) });
            using (var body = new SolidBrush(Color.WhiteSmoke))
                g.FillPolygon(body, new[] {
                    new PointF(cx, Y + Height), new PointF(cx + 12, Y + Height - 26), new PointF(cx + 12, Y + 6),
                    new PointF(cx - 12, Y + 6), new PointF(cx - 12, Y + Height - 26) });
            using (var a = new SolidBrush(accent))
                g.FillEllipse(a, cx - 6, Y + 12, 12, 14);
            if (Hp > 1)
                using (var p = new Pen(Color.Gold, 2)) g.DrawRectangle(p, X, Y, Width, Height - 8);
        }
    }
}
