using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Systems;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Objects
{
    /// <summary>
    /// Reusable scenery objects used by several scenes. Every function draws an object in its own
    /// LOCAL coordinates and positions it with a transformation matrix (Push/Pop) -> translation,
    /// scaling, shearing and reflection all run in the vertex shader.
    /// </summary>
    public static class Props
    {
        public static float Wrap(float v, float period) { v %= period; if (v < 0) v += period; return v; }

        public static void Sky(Renderer2D r, ThemeManager t, int dayTop, int dayBot, int nightTop, int nightBot)
            => Shapes.RectV(r, 0, 0, Renderer2D.WorldW, Renderer2D.WorldH, t.Mix(dayTop, nightTop), t.Mix(dayBot, nightBot));

        /// <summary>Stars: GL_POINTS with a slow twinkle (alpha from sin of time).</summary>
        public static void Stars(Renderer2D r, ThemeManager t, float time, float minY)
        {
            float n = t.NightAmount; if (n < 0.01f) return;
            GL.PointSize(3f);
            var v = r.Scratch; int k = 0; var rng = new Random(11);
            for (int i = 0; i < 140; i++)
            {
                float x = (float)rng.NextDouble() * Renderer2D.WorldW;
                float y = minY + (float)rng.NextDouble() * (Renderer2D.WorldH - minY);
                float tw = 0.55f + 0.45f * MathF.Sin(time * (1f + (i % 5) * 0.4f) + i);
                v[k++] = new Vertex(x, y, Colors.Rgb(255, 255, 240, n * tw));
            }
            r.Draw(PrimitiveType.Points, k);
        }

        /// <summary>Sun (day): disc pulses via SCALE, rays rotate via ROTATION. Moon (night): disc + crescent.</summary>
        public static void SunMoon(Renderer2D r, ThemeManager t, float x, float y, float time, Color4 sunCol)
        {
            float n = t.NightAmount;
            if (n < 0.98f)
            {
                float pulse = 1f + 0.05f * MathF.Sin(time * 2f);
                float a = 1f - n;
                r.Push(Transformations.Scale(pulse) * Transformations.Translate(x, y));   // pulsing sun
                Shapes.DrawCircle(r, 0, 0, 70, Colors.Alpha(sunCol, 0.35f * a), Colors.Alpha(sunCol, 0f), 32);
                // لون المركز أصفر فاتح مضيء (قريب من الأبيض الدافئ) والحافة بلون sunCol الأصفر
                Shapes.DrawCircle(r, 0, 0, 38, Colors.Rgb(255, 255, 235, a), Colors.Alpha(sunCol, a), 32);
                r.Pop();
                r.Push(Transformations.Rotate(time * 0.25f) * Transformations.Translate(x, y)); // rotating rays
                for (int i = 0; i < 12; i++)
                {
                    float ang = MathHelper.TwoPi * i / 12f;
                    Shapes.DrawLine(r, MathF.Cos(ang) * 50, MathF.Sin(ang) * 50, MathF.Cos(ang) * 68, MathF.Sin(ang) * 68, Colors.Alpha(sunCol, a), 3f);
                }
                r.Pop();
            }
            if (n > 0.02f)
            {
                float mx = x - 40, my = y;
                Shapes.DrawCircle(r, mx, my, 90, Colors.Rgb(200, 215, 255, 0.18f * n), Colors.Rgb(200, 215, 255, 0f), 32);
                Shapes.DrawCircle(r, mx, my, 34, Colors.Rgb(244, 244, 232, n), 32);
                Shapes.DrawCircle(r, mx - 6, my + 3, 5, Colors.Rgb(205, 205, 195, n), 12);
                Shapes.DrawCircle(r, mx + 10, my - 9, 7, Colors.Rgb(205, 205, 195, n), 12);
            }
        }

        public static void Cloud(Renderer2D r, ThemeManager t, float x, float y, float s)
        {
            Color4 c = t.Mix(Colors.Rgb(255, 255, 255, 0.95f), Colors.Rgb(70, 82, 120, 0.55f));
            Color4 e = Colors.Alpha(c, 0f);
            r.Push(Transformations.Scale(s) * Transformations.Translate(x, y));
            Shapes.DrawEllipse(r, 0, 0, 62, 22, c, 28);
            Shapes.DrawCircle(r, -24, 16, 24, c, 24);
            Shapes.DrawCircle(r, 10, 24, 30, c, 24);
            Shapes.DrawCircle(r, 40, 12, 20, c, 24);
            Shapes.DrawEllipse(r, 0, -8, 70, 16, Colors.Alpha(c, 0.4f), e, 24);
            r.Pop();
        }

        /// <summary>Layered ridge: triangle strip between baseY and a sum-of-sines height. scroll shifts it (parallax).</summary>
        public static void Ridge(Renderer2D r, float baseY, float amp, float wavelen, float scroll, float seed, Color4 top, Color4 bottom)
        {
            const int N = 80; var v = r.Scratch; float step = Renderer2D.WorldW / (N - 1);
            for (int i = 0; i < N; i++)
            {
                float x = i * step, wx = (x + scroll) / wavelen;
                float h = amp * (0.55f * MathF.Sin(wx + seed) + 0.3f * MathF.Sin(wx * 2.3f + seed * 1.7f) + 0.15f * MathF.Sin(wx * 5.1f + seed * 0.3f) + 0.6f);
                v[2 * i] = new Vertex(x, baseY, bottom);
                v[2 * i + 1] = new Vertex(x, baseY + h, top);
            }
            r.Draw(PrimitiveType.TriangleStrip, 2 * N);
        }

        /// <summary>Roadside tree. Foliage sways with a SHEAR about the trunk base (x' = x + k*y).</summary>
        public static void Tree(Renderer2D r, ThemeManager t, float x, float y, float s, float time, float phase)
        {
            float k = 0.03f * MathF.Sin(time * 1.6f + phase);
            r.Push(Transformations.ShearX(k) * Transformations.Scale(s) * Transformations.Translate(x, y));
            Shapes.Quad(r, -7, 0, 7, 0, 5, 70, -5, 70, t.Mix(0x6b4528, 0x2a1d14));
            Color4 d = t.Mix(0x2f8a3a, 0x10301a), m = t.Mix(0x3fa34a, 0x143a20), l = t.Mix(0x62c25a, 0x1c4a2a);
            Shapes.DrawCircle(r, -22, 86, 30, d, 20);
            Shapes.DrawCircle(r, 24, 88, 28, d, 20);
            Shapes.DrawCircle(r, 0, 112, 38, m, l, 24);
            Shapes.DrawCircle(r, -8, 124, 20, l, m, 16);
            r.Pop();
        }

        public static void Palm(Renderer2D r, ThemeManager t, float x, float y, float s, float time, float phase)
        {
            float k = 0.05f * MathF.Sin(time * 1.3f + phase);
            r.Push(Transformations.ShearX(k) * Transformations.Scale(s) * Transformations.Translate(x, y));
            Shapes.Quad(r, -6, 0, 6, 0, 3, 120, -3, 120, t.Mix(0x8a6a44, 0x32261a));
            Color4 f = t.Mix(0x3f8f3a, 0x143a1e);
            for (int i = 0; i < 7; i++)
            {
                float a = MathHelper.DegreesToRadians(-20f + i * 34f);
                float lx = MathF.Cos(a) * 55, ly = MathF.Sin(a) * 30;
                Shapes.Triangle(r, 0, 120, lx * 0.5f - 3, 120 + ly * 0.5f + 12, lx, 120 + ly - 8 * (i % 2), f);
            }
            r.Pop();
        }

        public static void Grass(Renderer2D r, ThemeManager t, float x, float y, float time, float phase, float h = 22f)
        {
            float k = 0.35f * MathF.Sin(time * 2.2f + phase);   // time-dependent SHEAR
            r.Push(Transformations.ShearX(k) * Transformations.Translate(x, y));
            Color4 c = t.Mix(0x4cb04a, 0x153820), tip = t.Mix(0x7fd45e, 0x1f4f2c);
            Shapes.Triangle(r, -3, 0, c, 3, 0, c, 0, h, tip);
            Shapes.Triangle(r, -2, 0, c, -8, 0, c, -6, h * 0.7f, tip);
            r.Pop();
        }

        public static void StreetLight(Renderer2D r, ThemeManager t, float x, float y, float s)
        {
            float n = t.NightAmount;
            r.Push(Transformations.Scale(s) * Transformations.Translate(x, y));
            Color4 pole = t.Mix(0x4d5560, 0x1c2128);
            Shapes.Quad(r, -4, 0, 4, 0, 3, 190, -3, 190, pole);
            Shapes.DrawLine(r, 0, 188, 48, 204, pole, 5f);
            Shapes.Quad(r, 38, 200, 64, 200, 58, 194, 40, 194, pole);
            Shapes.Triangle(r, 42, 194, 60, 194, 51, 188, Colors.Lerp(Colors.Rgb(230, 230, 200), Colors.Rgb(255, 238, 150), n));
            if (n > 0.01f)
            {
                var v = r.Scratch;                          // light cone with alpha falloff
                v[0] = new Vertex(51, 190, Colors.Rgb(255, 235, 150, 0.5f * n));
                v[1] = new Vertex(-20, -y / s, Colors.Rgb(255, 235, 150, 0f));
                v[2] = new Vertex(120, -y / s, Colors.Rgb(255, 235, 150, 0f));
                r.Draw(PrimitiveType.TriangleFan, 3);
                Shapes.DrawCircle(r, 51, 190, 40, Colors.Rgb(255, 235, 150, 0.55f * n), Colors.Rgb(255, 235, 150, 0f), 20);
            }
            r.Pop();
        }

        public static void RoadSign(Renderer2D r, ThemeManager t, float x, float y, Color4 face)
        {
            Shapes.Quad(r, x - 3, y, x + 3, y, x + 3, y + 90, x - 3, y + 90, t.Mix(0x8a8f96, 0x30343a));
            Color4 f = t.Mix(face, Colors.Mul(face, 0.35f));
            Shapes.Quad(r, x - 26, y + 60, x + 26, y + 60, x + 26, y + 112, x - 26, y + 112, Colors.White);
            Shapes.Quad(r, x - 22, y + 64, x + 22, y + 64, x + 22, y + 108, x - 22, y + 108, f);
            Shapes.DrawLine(r, x - 12, y + 86, x + 12, y + 86, Colors.White, 5f);
        }

        /// <summary>Pedestrian. facing = +1 / -1; REFLECTION matrix flips the figure when walking left.</summary>
        public static void Pedestrian(Renderer2D r, ThemeManager t, float x, float y, float facing, float walkPhase, Color4 shirt)
        {
            Matrix4 flip = facing >= 0 ? Matrix4.Identity : Transformations.ReflectX();
            r.Push(flip * Transformations.Translate(x, y));
            float sw = MathF.Sin(walkPhase) * 9f;
            Color4 skin = t.Mix(0xe0b08a, 0x6a5444), pants = t.Mix(0x2f3b52, 0x141a28), sh = t.Mix(shirt, Colors.Mul(shirt, 0.4f));
            Shapes.DrawLine(r, 0, 26, sw, 0, pants, 5f);
            Shapes.DrawLine(r, 0, 26, -sw, 0, pants, 5f);
            Shapes.Quad(r, -8, 26, 8, 26, 7, 56, -7, 56, sh);
            Shapes.DrawLine(r, 0, 52, -sw * 0.8f, 30, skin, 4f);
            Shapes.DrawLine(r, 0, 52, sw * 0.8f, 30, skin, 4f);
            Shapes.DrawCircle(r, 0, 66, 9, skin, 16);
            Shapes.DrawEllipse(r, -1, 70, 9, 6, t.Mix(0x2b1d14, 0x0c0806), 14);
            r.Pop();
        }

        /// <summary>Generic secondary vehicle (a hatchback, NOT the player car). Dir=-1 mirrors it using ReflectX.</summary>
        public static void OtherCar(Renderer2D r, ThemeManager t, float x, float y, float dir, Color4 paint, float wheelAngle)
        {
            Matrix4 flip = dir >= 0 ? Matrix4.Identity : Transformations.ReflectX();
            r.Push(flip * Transformations.Translate(x, y));
            float n = t.NightAmount;
            Shapes.DrawEllipse(r, 0, 2, 100, 7, Colors.Alpha(Colors.Black, 0.3f), Colors.Alpha(Colors.Black, 0f), 20);
            Color4 p = t.Mix(paint, Colors.Mul(paint, 0.45f));
            Shapes.Fan(r, new float[] { -96, 12, -98, 40, -80, 56, -52, 74, 20, 76, 54, 56, 96, 44, 98, 14 }, 8, p);
            Color4 g = t.Mix(Colors.Rgb(120, 150, 175), Colors.Rgb(26, 36, 56));
            Shapes.Quad(r, -76, 54, -50, 70, 14, 72, 14, 54, g);
            Shapes.Quad(r, 20, 54, 20, 72, 48, 56, 48, 54, g);
            Shapes.Triangle(r, 88, 44, 98, 40, 90, 34, Colors.Lerp(Colors.Rgb(230, 230, 220), Colors.Rgb(255, 250, 190), n));
            Shapes.Rect(r, -99, 28, 5, 8, Colors.Lerp(Colors.Rgb(150, 10, 18), Colors.Rgb(240, 30, 30), n));
            foreach (float wx in new[] { -58f, 58f })
            {
                Shapes.DrawCircle(r, wx, 16, 16, Colors.Rgb(20, 20, 22), 20);
                r.Push(Transformations.Rotate(-wheelAngle) * Transformations.Translate(wx, 16));
                Shapes.DrawCircle(r, 0, 0, 9, Colors.Rgb(170, 174, 180), 14);
                for (int i = 0; i < 5; i++) { float a = i * 1.2566f; Shapes.DrawLine(r, 0, 0, MathF.Cos(a) * 9, MathF.Sin(a) * 9, Colors.Rgb(60, 62, 68), 1f); }
                r.Pop();
            }
            r.Pop();
        }

        /// <summary>Scrolling lane dashes, GL_TRIANGLES quads.</summary>
        public static void Dashes(Renderer2D r, float scroll, float y, float dashLen, float gap, float thick, Color4 c)
        {
            float period = dashLen + gap; float start = -Wrap(scroll, period);
            for (float x = start; x < Renderer2D.WorldW; x += period)
                Shapes.Rect(r, x, y, dashLen, thick, c);
        }
    }
}
