using System.Drawing;
using SpaceShooter.Core;

namespace SpaceShooter.Extensions
{
    /// <summary>Purely visual effect; not solid so it never collides.</summary>
    public class Explosion : GameObject
    {
        private int life = 22;
        private readonly float maxRadius;
        private readonly float cx, cy;

        public Explosion(float centerX, float centerY, float size)
        {
            cx = centerX; cy = centerY; maxRadius = size / 2f;
            SoundManager.Play(Sfx.Explosion);
        }

        public override bool IsSolid { get { return false; } }

        public override void Update()
        {
            if (--life <= 0) IsAlive = false;
        }

        public override void Draw(Graphics g)
        {
            float t = 1f - life / 22f;
            float r = maxRadius * t;
            int alpha = (int)(255 * (1f - t));
            using (var b = new SolidBrush(Color.FromArgb(alpha, Color.OrangeRed)))
                g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
            using (var b = new SolidBrush(Color.FromArgb(alpha, Color.Yellow)))
                g.FillEllipse(b, cx - r / 2, cy - r / 2, r, r);
        }
    }
}
