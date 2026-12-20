namespace SpaceShooter.Interfaces
{
    
    public interface IPhysicsObject
    {
        float VelocityX { get; set; }
        float VelocityY { get; set; }
        float AccelerationY { get; set; }
        float MaxSpeed { get; set; }
    }
}
