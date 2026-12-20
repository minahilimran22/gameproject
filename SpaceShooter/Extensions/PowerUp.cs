using System.Drawing;
using SpaceShooter.Core;
using SpaceShooter.Entities;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Extensions
{
    public enum PowerUpType { Health, RapidFire }

    public class PowerUp : GameObject, IPhysicsObject
    {
        public PowerUpType Type { get; private set; }
        public float VelocityX { get; set; }
        public float VelocityY { get; set; }
        public float AccelerationY { get; set; }
        public float MaxSpeed { get; set; }

        public PowerUp(float x, float y, PowerUpType type)
        {
            X = x; Y = y; Width = 26; Height = 26;
            Type = type;
            VelocityY = 2.2f; MaxSpeed = 4f;
        }

        public override void Update()
        {
            if (Y > Game.Height) IsAlive = false;
        }

        public override void OnCollision(ICollidable other)
        {
            var p = other as Player;
            if (p == null) return;
            if (Type == PowerUpType.Health) p.Heal(30);
            else p.ActivateRapidFire(300);
            Game.AddScore(10);
            SoundManager.Play(Sfx.PowerUp);
            IsAlive = false;
        }

        public override void Draw(Graphics g)
        {
            Color c = Type == PowerUpType.Health ? Color.LimeGreen : Color.Orange;
            using (var b = new SolidBrush(c)) g.FillEllipse(b, X, Y, Width, Height);
            g.DrawEllipse(Pens.White, X, Y, Width, Height);
            using (var f = new Font("Consolas", 11, FontStyle.Bold))
                g.DrawString(Type == PowerUpType.Health ? "+" : "R", f, Brushes.White, X + 6, Y + 4);
        }
    }
}
