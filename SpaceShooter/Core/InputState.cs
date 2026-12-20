using System.Collections.Generic;
using System.Windows.Forms;

namespace SpaceShooter.Core
{
    /// <summary>Tracks which keys are currently held down (asynchronous input).</summary>
    public class InputState
    {
        private readonly HashSet<Keys> down = new HashSet<Keys>();

        public void KeyDown(Keys k) { down.Add(k); }
        public void KeyUp(Keys k) { down.Remove(k); }
        public void Clear() { down.Clear(); }

        public bool IsDown(params Keys[] keys)
        {
            foreach (var k in keys)
                if (down.Contains(k)) return true;
            return false;
        }
    }
}
