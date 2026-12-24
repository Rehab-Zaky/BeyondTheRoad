using System;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Graphics
{
    public static class Colors
    {
        public static Color4 Rgb(int r, int g, int b, float a = 1f) => new Color4(r / 255f, g / 255f, b / 255f, a);
        public static Color4 Hex(int rgb, float a = 1f) => Rgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255, a);
        public static Color4 Lerp(Color4 a, Color4 b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return new Color4(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t, a.A + (b.A - a.A) * t);
        }
        public static Color4 Alpha(Color4 c, float a) => new Color4(c.R, c.G, c.B, a);
        public static Color4 Mul(Color4 c, float k) => new Color4(Math.Min(1, c.R * k), Math.Min(1, c.G * k), Math.Min(1, c.B * k), c.A);
        public static readonly Color4 White = new Color4(1, 1, 1, 1);
        public static readonly Color4 Black = new Color4(0, 0, 0, 1);
        public static readonly Color4 Clear = new Color4(0, 0, 0, 0);
    }
}
