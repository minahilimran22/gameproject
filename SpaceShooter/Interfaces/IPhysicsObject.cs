namespace SpaceShooter.Interfaces
{
    /// <summary>Objects whose position is integrated by PhysicsSystem (velocity + acceleration).</summary>
    public interface IPhysicsObject
    {
        float VelocityX { get; set; }
        float VelocityY { get; set; }
        float AccelerationY { get; set; }
        float MaxSpeed { get; set; }
    }
}
