using System.Drawing;

namespace SpaceShooter.Interfaces
{
    public interface ICollidable
    {
        Rectangle Bounds { get; }
        bool IsSolid { get; }
        void OnCollision(ICollidable other);
    }
}
