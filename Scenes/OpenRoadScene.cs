using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Scenes
{
    /// <summary>
    /// Scene 1 - Open Road.
    /// Moving objects (different speeds): far hills x0.05, near hills x0.15, trees/lights/signs x1.0 (same as road),
    /// clouds (own drift), oncoming car (own speed), road dashes x1.0, swaying grass (shear).
    /// Objects: sky, sun/moon, clouds, 2 hill layers, road, dashes, trees, streetlights, signs, grass, bushes, oncoming car.
    /// </summary>
    public sealed class OpenRoadScene : SceneBase
    {
        public override string Name => "OPEN ROAD";
        private float _cloudX, _oncomingX, _dustAcc, _oncomingWheel;

        public override void Enter(GameContext g) { Reset(g); }
        public override void Reset(GameContext g)
        {
            g.Ctl.Distance = 0; Clock = 0; _cloudX = 0; _oncomingX = 2400; _dustAcc = 0; g.Dust.Clear();
        }

        public override void Update(GameContext g, float dt)
        {
            Clock += dt;
            g.Ctl.SpeedCap = float.MaxValue;
            _cloudX += 14f * dt;                                   // clouds drift slowly
            _oncomingX -= 260f * dt;   // oncoming car's own world-space speed (260 u/s); the scroll is added when drawing
            if (_oncomingX - g.Ctl.Distance + GameContext.CarScreenX < -400)
                _oncomingX = g.Ctl.Distance + 1800f + Hash((int)(Clock * 10)) * 1500f;
            _oncomingWheel += 260f * dt / 17f;
        }

        public override void Draw(GameContext g)
        {
            var r = g.R; var t = g.Theme; float d = g.Ctl.Distance; float n = t.NightAmount;
            Props.Sky(r, t, 0x3f9cf0, 0xcfe9ff, 0x050b24, 0x1a2a56);
            Props.Stars(r, t, Clock, 330);
            Props.SunMoon(r, t, 1220, 720, Clock, Colors.Rgb(255, 214, 90));
            for (int i = 0; i < 4; i++)
                Props.Cloud(r, t, Props.Wrap(i * 520 + 150 + _cloudX * (0.6f + 0.25f * i) - d * 0.02f, 2300f) - 300, 690 - i * 55 + (i % 2) * 30, 0.9f + 0.25f * i);

            Props.Ridge(r, 190, 190, 210, d * 0.05f, 1.3f, t.Mix(0x8fb0d8, 0x16204a), t.Mix(0xb8d0ea, 0x1e2a58));
            Props.Ridge(r, 190, 130, 150, d * 0.15f, 4.1f, t.Mix(0x5fa86a, 0x0f2a24), t.Mix(0x7fc080, 0x143a2c));

            // meadow
            Shapes.RectV(r, 0, 150, Renderer2D.WorldW, 120, t.Mix(0x5cb85c, 0x103020), t.Mix(0x3e9a48, 0x0b2418));

            // bushes + trees (slightly slower than road = further from camera)
            Row(d * 0.55f, 170, 0, (sx, i) => DrawBush(r, t, sx, 255 + Hash(i) * 20, 0.8f + Hash(i + 9) * 0.5f));
            Row(d * 0.7f, 330, 0, (sx, i) => Props.Tree(r, t, sx, 240 + Hash(i) * 25, 0.9f + Hash(i + 5) * 0.5f, Clock, i));

            // sidewalk, road
            Shapes.Rect(r, 0, 196, Renderer2D.WorldW, 22, t.Mix(0xb8b4aa, 0x3a3c44));
            Shapes.Rect(r, 0, 192, Renderer2D.WorldW, 5, t.Mix(0x8c8880, 0x24262c));
            Shapes.RectV(r, 0, 24, Renderer2D.WorldW, 168, t.Mix(0x555a62, 0x1c1f26), t.Mix(0x42464e, 0x14161c));
            Shapes.Rect(r, 0, 184, Renderer2D.WorldW, 4, Colors.Rgb(235, 235, 235, 0.85f));      // edge line
            Shapes.Rect(r, 0, 30, Renderer2D.WorldW, 4, Colors.Rgb(235, 235, 235, 0.85f));
            Props.Dashes(r, d, 108, 80, 60, 5, Colors.Rgb(245, 230, 120));
            // procedural asphalt speckle (GL_POINTS)
            DrawSpeckle(r, d);

            // roadside objects at road speed
            Row(d, 520, 0, (sx, i) => Props.StreetLight(r, t, sx + 60, 198, 1.0f));
            Row(d, 1900, 700, (sx, i) => Props.RoadSign(r, t, sx, 200, Colors.Rgb(30, 110, 190)));
            Row(d, 46, 0, (sx, i) => Props.Grass(r, t, sx, 196, Clock, i * 0.7f, 14 + Hash(i) * 16));

            // oncoming vehicle in the far lane
            Props.OtherCar(r, t, _oncomingX - d + GameContext.CarScreenX, 122, -1f, Colors.Rgb(40, 110, 200), _oncomingWheel);

            // the shared player car
            g.Dust.Draw(r, n);
            DrawCar(g, GameContext.GroundY);
        }

        private static void DrawBush(Renderer2D r, Systems.ThemeManager t, float x, float y, float s)
        {
            r.Push(Transformations.Scale(s) * Transformations.Translate(x, y));
            Shapes.DrawCircle(r, -14, 8, 18, t.Mix(0x2f8a3a, 0x0e2a18), 16);
            Shapes.DrawCircle(r, 10, 10, 22, t.Mix(0x3fa34a, 0x12331d), t.Mix(0x2a7a34, 0x0e2a18), 16);
            r.Pop();
        }

        private static void DrawSpeckle(Renderer2D r, float d)
        {
            var v = r.Scratch; int k = 0; float off = Props.Wrap(d, 400f);
            for (int i = 0; i < 90; i++)
            {
                float x = Props.Wrap(Hash(i) * 400f - off + 400f, 400f) + (i % 4) * 400f;
                float y = 40 + Hash(i + 300) * 140f;
                v[k++] = new Vertex(x, y, Colors.Rgb(120, 124, 132, 0.35f));
            }
            OpenTK.Graphics.OpenGL4.GL.PointSize(2f);
            r.Draw(OpenTK.Graphics.OpenGL4.PrimitiveType.Points, k);
        }
    }
}
