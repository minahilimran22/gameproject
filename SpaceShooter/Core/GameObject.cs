using System.Drawing;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Core
{
    /// <summary>Base class of everything that lives in the game world.</summary>
    public abstract class GameObject : ICollidable
    {
        public float X, Y;
        public int Width, Height;
        public bool IsAlive = true;
        public Game Game { get; internal set; }

        public virtual Rectangle Bounds
        {
            get { return new Rectangle((int)X, (int)Y, Width, Height); }
        }

        public virtual bool IsSolid { get { return true; } }

        public float CenterX { get { return X + Width / 2f; } }
        public float CenterY { get { return Y + Height / 2f; } }

        public virtual void Update() { }
        public abstract void Draw(Graphics g);
        public virtual void OnCollision(ICollidable other) { }
    }
}
