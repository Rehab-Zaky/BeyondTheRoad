using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using BeyondTheRoad.Systems;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Scenes
{
    /// <summary>
    /// Scene 3 - Giza. Three DIFFERENT pyramids composed after the supplied panorama (Menkaure, Khafre with its
    /// limestone cap, Khufu) plus the small queens' pyramids and the Great Sphinx (drawn from general knowledge of its
    /// well-known profile - no Sphinx photo was supplied, so it is an approximation).
    /// The pyramids themselves are fixed (stable landmark); everything else moves at different speeds:
    /// clouds (own drift), far dunes x0.04, near dunes x0.12, Sphinx/palms/rocks/signs x1.0, dust particles.
    /// </summary>
    public sealed class PyramidsScene : SceneBase
    {
        public override string Name => "GIZA PYRAMIDS";
        private float _cloudX, _dustAcc;
        private const float SphinxWorldX = 3300f, SignPeriod = 5200f;

        public override void Enter(GameContext g) { Reset(g); }
        public override void Reset(GameContext g) { g.Ctl.Distance = 0; Clock = 0; _cloudX = 0; _dustAcc = 0; g.Dust.Clear(); }

        public override void Update(GameContext g, float dt)
        {
            Clock += dt; _cloudX += 12f * dt;
            g.Ctl.SpeedCap = float.MaxValue;
            EmitDust(g, GameContext.GroundY, dt, ref _dustAcc, 26f);
        }

        public override void Draw(GameContext g)
        {
            var r = g.R; var t = g.Theme; float d = g.Ctl.Distance; float n = t.NightAmount;
            Props.Sky(r, t, 0x4aa0e8, 0xf6e2b8, 0x050a22, 0x2a2c52);
            Props.Stars(r, t, Clock, 300);
            Props.SunMoon(r, t, 1330, 760, Clock, Colors.Rgb(255, 200, 80));
            for (int i = 0; i < 3; i++) Props.Cloud(r, t, Props.Wrap(i * 700 + _cloudX * (0.8f + 0.3f * i), 2300f) - 300, 730 - i * 45, 0.8f + 0.25f * i);

            // 1. رسم الأرضية الرملية الأساسية اللي هتشيل الأهرامات (تغطية الفراغ الأزرق)
            // غيرنا الارتفاع عشان يغطي المسافة لحد الأهرامات
            Shapes.RectV(r, 0, 150, Renderer2D.WorldW, 250, t.Mix(0xd4a762, 0x1e1e34), t.Mix(0xe3c48c, 0x2a2a48));

            // distant dunes + haze
            Props.Ridge(r, 350, 40, 260, d * 0.02f, 2.2f, t.Mix(0xe3c48c, 0x2a2a48), t.Mix(0xf0d9a8, 0x34345a));

            // THE PYRAMIDS (static for stability)
            DrawQueens(r, t, 300, 310);
            DrawPyramid(r, t, 1150, 310, 400, 222, false, 0);    // Khufu (right, farther)
            DrawPyramid(r, t, 640, 305, 430, 262, true, 1);       // Khafre (limestone cap)
            DrawPyramid(r, t, 330 + 150, 300, 340, 190, false, 2); // Menkaure (nearest, smaller, dark casing band)

            // haze at the base to blend with desert (غيرنا اللون ليكون رمللي أكتر)
            Shapes.RectV(r, 0, 300, Renderer2D.WorldW, 60, Colors.Alpha(t.Mix(0xe3c48c, 0x2a2a48), 0.8f), Colors.Alpha(t.Mix(0xe3c48c, 0x2a2a48), 0f));

            // التل التاني (قبل الطريق)
            Props.Ridge(r, 214, 60, 200, d * 0.12f, 5.3f, t.Mix(0xe8c88a, 0x23233c), t.Mix(0xd9b673, 0x1a1a30));

            // 2. الأرضية القريبة من الطريق (تم توحيد لونها لتكون رملية)
            Shapes.RectV(r, 0, 150, Renderer2D.WorldW, 70, t.Mix(0xd4a762, 0x1e1e34), t.Mix(0xc49958, 0x171728));

            // roadside desert details at road speed
            Row(d, 420, 80, (sx, i) => { if (Hash(i) > 0.35f) Props.Palm(r, t, sx, 222 + Hash(i + 2) * 22, 0.8f + Hash(i + 7) * 0.5f, Clock, i); });
            Row(d, 130, 0, (sx, i) => DrawRock(r, t, sx + Hash(i) * 80, 214 + Hash(i + 4) * 26, 0.6f + Hash(i + 8)));
            Row(d, 60, 0, (sx, i) => { if (Hash(i + 20) > 0.45f) Props.Grass(r, t, sx, 200 + Hash(i) * 10, Clock, i, 10 + Hash(i) * 10); });

            // Great Sphinx beside the road
            DrawSphinx(r, t, SphinxWorldX - d + GameContext.CarScreenX, 224, 1.0f);

            // road
            Shapes.Rect(r, 0, 196, Renderer2D.WorldW, 18, t.Mix(0xcaa46a, 0x2c2a3a));
            Shapes.Rect(r, 0, 192, Renderer2D.WorldW, 5, t.Mix(0x9c8458, 0x22202e));
            Shapes.RectV(r, 0, 24, Renderer2D.WorldW, 168, t.Mix(0x5d5f66, 0x1d1f28), t.Mix(0x484a52, 0x14161d));
            Shapes.Rect(r, 0, 184, Renderer2D.WorldW, 4, Colors.Rgb(240, 240, 240, 0.8f));
            Shapes.Rect(r, 0, 30, Renderer2D.WorldW, 4, Colors.Rgb(240, 240, 240, 0.8f));
            Props.Dashes(r, d, 108, 80, 60, 5, Colors.Rgb(245, 235, 190));

            // heritage sign
            Row(d, SignPeriod, 800, (sx, i) => DrawHeritageSign(r, g, t, sx));

            g.Dust.Tint = t.Mix(Colors.Rgb(222, 190, 140), Colors.Rgb(120, 112, 130));
            g.Dust.Draw(r, n);
            DrawCar(g, GameContext.GroundY);
        }

        /// <summary>
        /// One pyramid = left lit face + right shaded face (triangles with per-vertex gradients), stone-course lines
        /// (GL_LINES), optional limestone cap (Khafre) or dark granite casing (Menkaure).
        /// </summary>
        private void DrawPyramid(Renderer2D r, ThemeManager t, float cx, float by, float w, float h, bool cap, int variant)
        {
            if (w <= 0) return;
            float hw = w * 0.5f, ax = cx + (variant == 0 ? 6 : 0), ay = by + h;
            Color4 litTop = t.Mix(0xe2b87a, 0x4a4a6a), litBot = t.Mix(0xb98a52, 0x2e2e4c);
            Color4 shTop = t.Mix(0xb08850, 0x32324e), shBot = t.Mix(0x8c6638, 0x232338);
            // left (sunlit) face and right (shaded) face
            Shapes.Triangle(r, cx - hw, by, litBot, ax, by, Colors.Lerp(litBot, litTop, 0.5f), ax, ay, litTop);
            Shapes.Triangle(r, ax, by, shBot, cx + hw, by, shBot, ax, ay, shTop);
            // stone courses (lines) on both faces
            Color4 course = Colors.Alpha(t.Mix(0x7a5a30, 0x1c1c30), 0.35f);
            for (int i = 1; i < 9; i++)
            {
                float f = i / 9f, y = by + h * f;
                float xl = (cx - hw) + (ax - (cx - hw)) * f, xr = (cx + hw) - ((cx + hw) - ax) * f;
                Shapes.DrawLine(r, xl, y, xr, y, course);
            }
            if (cap)   // Khafre's surviving limestone casing at the summit (lighter)
            {
                float f = 0.78f, y = by + h * f;
                float xl = (cx - hw) + (ax - (cx - hw)) * f, xr = (cx + hw) - ((cx + hw) - ax) * f;
                Shapes.Triangle(r, xl, y, t.Mix(0xf0dcb0, 0x60607e), ax, y, t.Mix(0xf4e4c0, 0x66668a), ax, ay, t.Mix(0xf8ecd0, 0x70709a));
                Shapes.Triangle(r, ax, y, t.Mix(0xd8c090, 0x40405e), xr, y, t.Mix(0xd8c090, 0x40405e), ax, ay, t.Mix(0xe6d2a4, 0x50506e));
            }
            if (variant == 2)  // Menkaure: darker granite lower casing
            {
                float f = 0.28f, y = by + h * f;
                float xl = (cx - hw) + (ax - (cx - hw)) * f, xr = (cx + hw) - ((cx + hw) - ax) * f;
                Color4 gl = t.Mix(0x8a5a40, 0x2a2438), gr = t.Mix(0x6a4430, 0x1e1a2c);
                Shapes.Quad(r, cx - hw, by, gl, ax, by, gl, ax, y, gl, xl, y, gl);
                Shapes.Quad(r, ax, by, gr, cx + hw, by, gr, xr, y, gr, ax, y, gr);
            }
            // ridge line (LINE_STRIP) emphasises silhouette
            Shapes.LineStrip(r, new float[] { cx - hw, by, ax, ay, cx + hw, by }, 3, Colors.Alpha(t.Mix(0x6a4a28, 0x10101e), 0.6f));
        }

        /// <summary>Three small stepped queens' pyramids (left of the panorama): stacked rectangles.</summary>
        private void DrawQueens(Renderer2D r, ThemeManager t, float x, float by)
        {
            for (int p = 0; p < 2; p++)
            {
                float bx = x - 150 + p * 110, w = 90 - p * 14;
                for (int s = 0; s < 4; s++)
                {
                    float sw = w - s * 18, sy = by + s * 11;
                    Shapes.RectV(r, bx + (w - sw) / 2, sy, sw, 11, t.Mix(0xd6aa6c, 0x3c3c5c), t.Mix(0xa9804a, 0x2a2a44));
                }
            }
        }

        private static void DrawRock(Renderer2D r, ThemeManager t, float x, float y, float s)
        {
            r.Push(Transformations.Scale(s) * Transformations.Translate(x, y));
            Shapes.Fan(r, new float[] { -18, 0, -12, 14, 4, 20, 20, 10, 24, 0 }, 5, t.Mix(0x9b7a52, 0x2a2438));
            Shapes.Triangle(r, 4, 20, 20, 10, 24, 0, t.Mix(0x7a5c3a, 0x1c1828));
            r.Pop();
        }

        /// <summary>
        /// Sphinx (side view facing the road/right... faces +X): body (fan), haunch, forepaws, head with nemes headdress.
        /// APPROXIMATION from the well-known profile; local origin at ground level, ~330 wide.
        /// </summary>
        private void DrawSphinx(Renderer2D r, ThemeManager t, float x, float y, float s)
        {
            if (x < -500 || x > 2100) return;
            r.Push(Transformations.Scale(s) * Transformations.Translate(x, y));
            Color4 lit = t.Mix(0xd8ae6e, 0x4a4868), mid = t.Mix(0xbc9054, 0x38364e), dark = t.Mix(0x8e6a3a, 0x24223a);
            Shapes.DrawEllipse(r, 150, 2, 190, 9, Colors.Alpha(Colors.Black, 0.25f), Colors.Alpha(Colors.Black, 0f), 24);
            Shapes.Fan(r, new float[] { 0, 0, 4, 60, 30, 92, 90, 100, 150, 96, 190, 80, 215, 60, 220, 28, 330, 28, 332, 0 }, 10, lit);      // body + paws
            Shapes.Fan(r, new float[] { 0, 0, 4, 60, 30, 92, 70, 70, 60, 0 }, 5, mid);                                                      // haunch
            Shapes.Quad(r, 215, 28, 332, 28, 330, 14, 218, 14, dark);                                                                       // paw shadow
            Shapes.Fan(r, new float[] { 190, 80, 200, 150, 222, 168, 262, 162, 276, 130, 262, 70, 220, 60 }, 7, mid);                     // headdress (nemes)
            Shapes.Fan(r, new float[] { 232, 76, 232, 138, 252, 150, 272, 136, 270, 92, 252, 72 }, 6, lit);                                // face
            Shapes.Triangle(r, 262, 106, 276, 100, 268, 92, dark);                                                                         // nose shade
            Shapes.DrawCircle(r, 258, 124, 3, dark, 8);                                                                                    // eye
            Shapes.DrawLine(r, 242, 150, 196, 90, dark, 2f);                                                                               // headdress fold
            Shapes.DrawLine(r, 120, 96, 120, 30, Colors.Alpha(dark, 0.5f), 2f);
            r.Pop();
        }

        private void DrawHeritageSign(Renderer2D r, GameContext g, ThemeManager t, float sx)
        {
            float y = 212, w = 520, h = 96;
            Color4 post = t.Mix(0x6a4a2a, 0x24180e);
            Shapes.Quad(r, sx + 40, y, sx + 54, y, sx + 54, y + 150, sx + 40, y + 150, post);
            Shapes.Quad(r, sx + w - 54, y, sx + w - 40, y, sx + w - 40, y + 150, sx + w - 54, y + 150, post);
            Shapes.RoundRect(r, sx, y + 130, w, h, 10, t.Mix(0x3a2a18, 0x100a06));
            Shapes.RoundRect(r, sx + 6, y + 136, w - 12, h - 12, 8, t.Mix(0x7a4e1e, 0x24180c));

            // 1. صغرنا حجم الخط لـ 0.9f عشان يدخل جوه اللافتة
            g.Text.Draw("EGYPTIAN HERITAGE", sx + w * 0.5f, y + 205, 0.9f, t.Mix(Colors.Rgb(255, 232, 170), Colors.Rgb(255, 232, 170)), true);

            // 2. صغرنا حجم الخط التاني لـ 0.75f وظبطناه تحته
            g.Text.Draw("- GIZA PYRAMIDS -", sx + w * 0.5f, y + 160, 0.75f, Colors.Rgb(255, 214, 120), true);
        }
    }
}
