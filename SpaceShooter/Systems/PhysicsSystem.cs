using System;
using System.Collections.Generic;
using SpaceShooter.Core;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Systems
{
    /// <summary>Integrates velocity/acceleration for every IPhysicsObject.</summary>
    public class PhysicsSystem
    {
        public void Step(List<GameObject> objects)
        {
            foreach (var o in objects)
            {
                var p = o as IPhysicsObject;
                if (p == null || !o.IsAlive) continue;

                p.VelocityY = Math.Min(p.VelocityY + p.AccelerationY, p.MaxSpeed);
                o.X += p.VelocityX;
                o.Y += p.VelocityY;
            }
        }
    }
}
