using System;
using BeyondTheRoad.Graphics;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Systems
{
    /// <summary>
    /// Global Light/Dark theme shared by all scenes. Night goes smoothly 0 (day) -> 1 (night)
    /// over ~1.2 s; every scene blends its palette with Mix(day, night).
    /// (2D "lighting" = gradients + alpha blending; it is not physically-based lighting.)
    /// </summary>
    public sealed class ThemeManager
    {
        public bool DarkTarget { get; private set; }
        public float Night { get; private set; }
        public bool IsDark => DarkTarget;
        public void Toggle() { DarkTarget = !DarkTarget; }
        public void Update(float realDt)
        {
            float target = DarkTarget ? 1f : 0f;
            float step = realDt / 1.2f;
            Night = Night < target ? Math.Min(target, Night + step) : Math.Max(target, Night - step);
        }
        /// <summary>Smoothstep-eased blend of a day and a night colour.</summary>
        public Color4 Mix(Color4 day, Color4 night)
        {
            float t = Night * Night * (3f - 2f * Night);
            return Colors.Lerp(day, night, t);
        }
        public Color4 Mix(int dayHex, int nightHex) => Mix(Colors.Hex(dayHex), Colors.Hex(nightHex));
        /// <summary>Convenience for objects that only exist at night (stars, beams, lit windows).</summary>
        public float NightAmount => Night * Night * (3f - 2f * Night);
    }
}
