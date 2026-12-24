using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Systems;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Objects
{
    /// <summary>
    /// THE shared car: a 4-door sports saloon (fastback coupe-style silhouette, red paint, dark
    /// multi-spoke wheels with red calipers) built from the supplied side-profile reference
    /// (Porsche Panamera) + the AMG wheel close-up. One model, drawn by every scene.
    /// Local coordinates: origin = ground point under the car's centre, facing +X, ~330 units long.
    /// Only runtime state (wheel angle, brake state, lights) varies between scenes.
    /// </summary>
    public sealed class Car
    {
        public const float WheelBaseHalf = 105f;   // wheel centres at x = ±105
        public const float WheelY = 24f;

        public static readonly Color4 Paint = Colors.Rgb(200, 16, 30);
        public static readonly Color4 PaintDark = Colors.Rgb(132, 8, 20);
        public static readonly Color4 PaintLight = Colors.Rgb(244, 78, 78);

        private static readonly float[] BodyPts =
        {
            -164, 16,  -166, 36,  -158, 52,  -138, 60,  -100, 70,  -58, 82,  -10, 86,
              38, 82,    74, 66,   118, 58,   150, 50,   166, 36,   164, 18,  150, 14, -150, 14
        };
        private static readonly float[] GlassPts =
        {
            -110, 66,  -58, 78,  -12, 82,  38, 78,  70, 64,  64, 62,  -112, 62
        };

        /// <param name="brake">true while braking (tail-lights brighten)</param>
        public void Draw(Renderer2D r, ThemeManager theme, float wheelAngle, bool brake, float time)
        {
            float night = theme.NightAmount;

            // --- ground shadow (ellipse) ---
            Shapes.DrawEllipse(r, 0, 2, 175, 9, Colors.Alpha(Colors.Black, 0.35f), Colors.Alpha(Colors.Black, 0f), 32);

            // --- headlight beam (alpha gradient, fades to transparent) ---
            if (night > 0.01f)
            {
                var v = r.Scratch; float a = 0.55f * night;
                v[0] = new Vertex(160, 42, Colors.Rgb(255, 248, 200, a));
                v[1] = new Vertex(560, 120, Colors.Rgb(255, 240, 170, 0f));
                v[2] = new Vertex(600, 8, Colors.Rgb(255, 240, 170, 0f));
                v[3] = new Vertex(560, -30, Colors.Rgb(255, 240, 170, 0f));
                r.Draw(PrimitiveType.TriangleFan, 4);
                Shapes.DrawCircle(r, 160, 42, 36, Colors.Rgb(255, 250, 210, 0.5f * night), Colors.Rgb(255, 250, 210, 0f), 24);
                // rear red glow
                Shapes.DrawCircle(r, -166, 44, 34, Colors.Rgb(255, 30, 30, 0.45f * night), Colors.Rgb(255, 30, 30, 0f), 24);
            }

            // --- wheel arches (dark) and wheels are drawn behind body edge ---
            foreach (float wx in new[] { -WheelBaseHalf, WheelBaseHalf })
                Shapes.DrawCircle(r, wx, WheelY, 31, Colors.Rgb(14, 10, 12), 24);

            // --- body: fan silhouette, then shading layers ---
            Shapes.Fan(r, BodyPts, BodyPts.Length / 2, Paint);
            // upper shoulder highlight: gradient quads that follow the roofline
            Shapes.Quad(r, -158, 52, Colors.Alpha(PaintLight, 0.0f), -100, 70, Colors.Alpha(PaintLight, 0.55f),
                        150, 50, Colors.Alpha(PaintLight, 0.55f), 164, 36, Colors.Alpha(PaintLight, 0.0f));
            // lower body shade
            Shapes.RectV(r, -162, 14, 326, 16, Colors.Alpha(PaintDark, 0f), Colors.Alpha(PaintDark, 0.85f));
            // black rocker panel / diffuser
            Shapes.Rect(r, -140, 14, 280, 5, Colors.Rgb(22, 16, 18));
            Shapes.Rect(r, -166, 14, 20, 6, Colors.Rgb(22, 16, 18));
            Shapes.Rect(r, 146, 14, 18, 6, Colors.Rgb(22, 16, 18));

            // --- glass (tinted, gradient) + pillars ---
            Color4 glassTop = theme.Mix(Colors.Rgb(120, 150, 175), Colors.Rgb(30, 42, 64));
            Color4 glassBot = theme.Mix(Colors.Rgb(54, 70, 88), Colors.Rgb(12, 18, 30));
            Shapes.Quad(r, -112, 62, glassBot, -110, 66, glassTop, -58, 79, glassTop, -12, 83, glassTop);
            Shapes.Quad(r, -112, 62, glassBot, -12, 83, glassTop, 38, 79, glassTop, 66, 62, glassBot);
            Shapes.Triangle(r, 38, 79, 70, 64, 66, 62, glassTop);
            // B-pillar and C-pillar
            Shapes.Quad(r, -20, 62, -12, 62, -10, 83, -18, 83, Colors.Rgb(14, 10, 12));
            Shapes.Quad(r, -112, 62, -106, 62, -92, 74, -100, 72, Colors.Rgb(14, 10, 12));
            // window glint
            Shapes.DrawLine(r, -50, 66, -30, 78, Colors.Alpha(Colors.White, 0.35f), 3f);

            // --- door shut lines, handles, side blade ---
            var line = Colors.Rgb(110, 6, 16);
            Shapes.DrawLine(r, -14, 62, -14, 16, line);
            Shapes.DrawLine(r, 72, 60, 76, 18, line);
            Shapes.DrawLine(r, -108, 60, -112, 18, line);
            Shapes.Rect(r, -42, 52, 16, 3, Colors.Rgb(170, 12, 24));
            Shapes.Rect(r, 40, 52, 16, 3, Colors.Rgb(170, 12, 24));
            Shapes.DrawLine(r, -150, 36, 150, 38, Colors.Alpha(PaintDark, 0.7f), 2f); // character line
            // front side air-intake blade
            Shapes.Quad(r, 84, 28, 100, 30, 100, 40, 86, 42, Colors.Rgb(20, 14, 16));

            // --- mirror ---
            Shapes.Quad(r, 58, 64, 78, 62, 82, 70, 62, 72, PaintDark);
            Shapes.Quad(r, 60, 65, 76, 63, 80, 69, 63, 71, Paint);

            // --- front: headlight + grille lower intake ---
            Color4 lamp = Colors.Lerp(Colors.Rgb(210, 220, 230), Colors.Rgb(255, 252, 200), night);
            Shapes.Triangle(r, 130, 54, 160, 48, 152, 40, lamp);
            Shapes.Triangle(r, 130, 54, 152, 40, 128, 46, Colors.Lerp(lamp, Colors.Rgb(120, 130, 140), 0.4f));
            Shapes.Rect(r, 152, 20, 14, 10, Colors.Rgb(18, 14, 16));   // lower intake
            // --- rear: light bar (red strip) ---
            Color4 tail = brake ? Colors.Rgb(255, 40, 40) : Colors.Lerp(Colors.Rgb(150, 10, 18), Colors.Rgb(235, 20, 30), night);
            Shapes.Quad(r, -166, 44, -140, 50, -140, 46, -165, 40, tail);
            Shapes.Rect(r, -167, 30, 6, 6, tail);
            Shapes.Rect(r, -168, 22, 8, 4, Colors.Rgb(220, 140, 20)); // rear marker

            // --- wheels (rotation tied to distance) ---
            DrawWheel(r, -WheelBaseHalf, wheelAngle);
            DrawWheel(r, WheelBaseHalf, wheelAngle);
        }

        /// <summary>
        /// Wheel: tyre (triangle fan), sidewall ring (line loop), 10 twin-spoke rim, hub star, red caliper.
        /// The rotating part is drawn under Push(Rotate(-angle) about the hub): ROTATION transformation.
        /// Wheel centre is (wx, WheelY) : translation.
        /// </summary>
        private static void DrawWheel(Renderer2D r, float wx, float angle)
        {
            Shapes.DrawCircle(r, wx, WheelY, 24, Colors.Rgb(18, 18, 20), 32);                 // tyre
            Shapes.Annulus(r, wx, WheelY, 21.5f, 23.5f, Colors.Rgb(46, 46, 50), 32);           // sidewall highlight
            Shapes.DrawCircle(r, wx, WheelY, 18, Colors.Rgb(150, 156, 164), Colors.Rgb(70, 74, 82), 32); // rim disc (gradient)

            // Rotating group: matrix = Rotate(-angle) then Translate(hub)  (row-vector order)
            r.Push(Transformations.Rotate(-angle) * Transformations.Translate(wx, WheelY));
            // dark gaps between twin spokes
            for (int i = 0; i < 10; i++)
            {
                float a = MathHelper.TwoPi * i / 10f;
                float ca = MathF.Cos(a), sa = MathF.Sin(a);
                float cb = MathF.Cos(a + 0.3f), sb = MathF.Sin(a + 0.3f);
                Shapes.Triangle(r, ca * 5, sa * 5, ca * 17.5f, sa * 17.5f, cb * 17.5f, sb * 17.5f, Colors.Rgb(22, 22, 26));
            }
            // spokes as lines (GL_LINES, thick quads)
            for (int i = 0; i < 10; i++)
            {
                float a = MathHelper.TwoPi * i / 10f + 0.15f;
                Shapes.DrawLine(r, MathF.Cos(a) * 4, MathF.Sin(a) * 4, MathF.Cos(a) * 17.5f, MathF.Sin(a) * 17.5f, Colors.Rgb(190, 194, 200), 2.2f);
            }
            Shapes.Ring(r, 0, 0, 17.5f, Colors.Rgb(205, 208, 214), 32);
            Shapes.DrawCircle(r, 0, 0, 4.5f, Colors.Rgb(40, 40, 46), 12);
            Shapes.DrawCircle(r, 0, 0, 2.5f, Colors.Rgb(210, 212, 216), 10);
            r.Pop();

            // red brake caliper (does not rotate)
            Shapes.Quad(r, wx + 4, WheelY + 4, wx + 14, WheelY + 8, wx + 15, WheelY + 14, wx + 5, WheelY + 11, Colors.Rgb(214, 30, 30));
        }
    }
}
