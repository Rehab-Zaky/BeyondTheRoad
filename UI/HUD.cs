using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using BeyondTheRoad.Scenes;
using OpenTK.Mathematics;

namespace BeyondTheRoad.UI
{
    /// <summary>Minimal HUD: title/scene/speed/state/theme panel, compact key help, speedometer gauge.</summary>
    public sealed class HUD
    {
        public void Draw(GameContext g, string sceneName, bool paused)
        {
            var r = g.R; var tx = g.Text; var c = g.Ctl;
            Color4 txt = Colors.Rgb(235, 242, 255), dim = Colors.Rgb(150, 168, 200);

            // 1. ????? ?????? ??????? (????? ??? 400? ????? 145? ?????? ????? ???? ???? ???? ????)
            Shapes.RoundRect(r, 20, 725, 400, 145, 10, Colors.Rgb(8, 14, 28, 0.75f));

            // 2. ????? ?????? ?????? ???????
            tx.Draw("BEYOND THE ROAD", 35, 830, 0.85f, Colors.Rgb(255, 214, 100));
            tx.Draw(sceneName, 35, 800, 0.7f, txt);

            string state = paused ? "PAUSED" : c.State.ToString().ToUpperInvariant();
            tx.Draw("SPEED " + (int)Math.Round(c.CurrentSpeed) + " KM/H", 35, 775, 0.7f, txt);
            // ????? ????? ?????? ???? ???? ???? ??? ??????
            tx.Draw(state + "  |  " + (g.Theme.IsDark ? "DARK" : "LIGHT"), 35, 750, 0.6f, dim);

            // key help (bottom)
            Shapes.RoundRect(r, 20, 4, 800, 22, 8, Colors.Rgb(8, 14, 28, 0.55f));
            tx.Draw("RIGHT/LEFT speed   SPACE pause   R reset   D light/dark   1-4 scenes   ESC exit", 32, 10, 0.6f, dim);

            DrawSpeedometer(g, 1490, 120, 84);
            if (paused) tx.Draw("PAUSED", 800, 560, 2.0f, Colors.Rgb(255, 255, 255, 0.85f), true);
        }

        /// <summary>Gauge: dial (fan), tick marks (lines), arc (line strip), needle rotated by a ROTATION matrix.</summary>
        private void DrawSpeedometer(GameContext g, float cx, float cy, float rad)
        {
            var r = g.R; var tx = g.Text;
            Shapes.DrawCircle(r, cx, cy, rad + 8, Colors.Rgb(10, 16, 30, 0.78f), 40);
            Shapes.Ring(r, cx, cy, rad + 8, Colors.Rgb(120, 140, 190, 0.8f), 40);
            float a0 = MathHelper.DegreesToRadians(225f), a1 = MathHelper.DegreesToRadians(-45f);
            var arc = new float[2 * 31];
            for (int i = 0; i <= 30; i++) { float a = a0 + (a1 - a0) * i / 30f; arc[2 * i] = cx + MathF.Cos(a) * (rad - 6); arc[2 * i + 1] = cy + MathF.Sin(a) * (rad - 6); }
            Shapes.LineStrip(r, arc, 31, Colors.Rgb(110, 130, 180));
            for (int k = 0; k <= 12; k++)
            {
                float a = a0 + (a1 - a0) * k / 12f, c = MathF.Cos(a), s = MathF.Sin(a);
                Shapes.DrawLine(r, cx + c * (rad - 14), cy + s * (rad - 14), cx + c * (rad - 4), cy + s * (rad - 4),
                                k >= 10 ? Colors.Rgb(255, 90, 90) : Colors.Rgb(210, 220, 240), 2f);
            }
            float f = Math.Clamp(g.Ctl.CurrentSpeed / g.Ctl.MaxSpeed, 0f, 1f);
            float ang = a0 + (a1 - a0) * f;
            // needle drawn pointing +X then rotated about the dial centre
            r.Push(Transformations.Rotate(ang) * Transformations.Translate(cx, cy));
            Shapes.Triangle(r, 0, -3, rad - 18, 0, 0, 3, Colors.Rgb(255, 80, 70));
            r.Pop();
            Shapes.DrawCircle(r, cx, cy, 6, Colors.Rgb(230, 235, 245), 14);
            tx.Draw("" + (int)Math.Round(g.Ctl.CurrentSpeed), cx, cy - 22, 1.6f, Colors.White, true);
            tx.Draw("KM/H", cx, cy - 50, 0.8f, Colors.Rgb(150, 168, 200), true);
        }
    }
}