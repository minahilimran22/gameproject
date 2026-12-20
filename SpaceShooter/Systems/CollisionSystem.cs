using System.Collections.Generic;
using SpaceShooter.Core;

namespace SpaceShooter.Systems
{
    /// <summary>
    /// Detects rectangle overlaps. It only detects; what happens is decided by each
    /// object's OnCollision (polymorphism).
    /// </summary>
    public class CollisionSystem
    {
        public void Resolve(List<GameObject> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                for (int j = i + 1; j < objects.Count; j++)
                {
                    GameObject a = objects[i], b = objects[j];
                    if (!a.IsAlive || !b.IsAlive || !a.IsSolid || !b.IsSolid) continue;

                    if (a.Bounds.IntersectsWith(b.Bounds))
                    {
                        a.OnCollision(b);
                        b.OnCollision(a);
                    }
                }
            }
        }
    }
}
