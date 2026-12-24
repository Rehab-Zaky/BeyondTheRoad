using System.Collections.Generic;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace BeyondTheRoad.Core
{
    /// <summary>
    /// Keyboard state with edge detection. IsDown = held; WasPressed = true for exactly one frame
    /// (so holding D does not flicker the theme).
    /// </summary>
    public sealed class InputManager
    {
        private readonly HashSet<Keys> _down = new HashSet<Keys>();
        private readonly HashSet<Keys> _pressed = new HashSet<Keys>();

        public void OnKeyDown(Keys k, bool isRepeat)
        {
            if (!isRepeat) _pressed.Add(k);
            _down.Add(k);
        }
        public void OnKeyUp(Keys k) { _down.Remove(k); }
        public bool IsDown(Keys k) => _down.Contains(k);
        public bool WasPressed(Keys k) => _pressed.Contains(k);
        public void EndFrame() { _pressed.Clear(); }
    }
}
