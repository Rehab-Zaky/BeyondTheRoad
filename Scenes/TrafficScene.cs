using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using BeyondTheRoad.Systems;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Scenes
{
    /// <summary>
    /// Scene 2 - Traffic Control. Junctions repeat every 4500 world units (first stop line at 2600).
    /// Moving objects (different speeds): scrolling buildings x1.0 / skyline x0.3, clouds, two sidewalk pedestrians
    /// (+45 / -70 u/s), crossing pedestrian (red phase only), oncoming vehicle (230 u/s), traffic-light lenses (state machine).
    /// Transformations: ReflectX flips pedestrians/oncoming car, Scale makes the crossing pedestrian grow with depth.
    /// </summary>
    public sealed class TrafficScene : SceneBase
    {
        public override string Name => "TRAFFIC CONTROL";
        private const float FirstStop = 2600f, Spacing = 4500f, CarFront = 170f;

        public readonly TrafficSystem Traffic = new TrafficSystem();
        private float _cloudX, _otherW, _otherWheel, _pedA, _pedB, _crossT = -1f, _walkPhase, _dustAcc;
        private LightState _prevState = LightState.Green; private int _crossDir = 1;
        private bool _pedOnCrossing;

        public override void Enter(GameContext g) { Reset(g); }
        public override void Reset(GameContext g)
        {
            g.Ctl.Distance = 0; Clock = 0; Traffic.Reset(); _cloudX = 0; _otherW = 2200; _pedA = 900; _pedB = 2400; _crossT = -1; g.Dust.Clear(); _prevState = LightState.Green;
        }

        private static float StopLine(int k) => FirstStop + k * Spacing;
        private static float StopCenter(int k) => StopLine(k) - CarFront;
        private int NextJunction(float dist) => Math.Max(0, (int)MathF.Ceiling((dist - 6f - (FirstStop - CarFront)) / Spacing));

        public override void Update(GameContext g, float dt)
        {
            Clock += dt; _walkPhase += dt * 6f; _cloudX += 10f * dt;
            Traffic.Update(dt);
            _otherW -= 230f * dt; _otherWheel += 230f * dt / 17f;
            if (_otherW - g.Ctl.Distance + GameContext.CarScreenX < -400) _otherW = g.Ctl.Distance + 1900f + Hash((int)(Clock * 7)) * 1200f;
            _pedA += 45f * dt; _pedB -= 70f * dt;

            // crossing pedestrian: starts when the light turns red, walks for 4.5 s
            if (Traffic.State == LightState.Red && _prevState != LightState.Red) { _crossT = 0f; _crossDir = -_crossDir; }
            _prevState = Traffic.State;
            if (_crossT >= 0f) { _crossT += dt / 4.5f; if (_crossT > 1f) _crossT = -1f; }
            _pedOnCrossing = _crossT >= 0f;

            int k = NextJunction(g.Ctl.Distance);
            float sc = StopCenter(k);
            bool accel = g.Ctl.AcceleratorHeld;
            Traffic.CheckAttempt(g.Ctl, sc, k, accel);
            // pedestrians on the zebra block the car even when the light is green (collision prevention)
            g.Ctl.SpeedCap = Traffic.ComputeCap(g.Ctl, sc, k, _pedOnCrossing, dt);
            _ = dt;
            EmitDust(g, GameContext.GroundY, dt, ref _dustAcc, 0f);
        }

        public override void Draw(GameContext g)
        {
            var r = g.R; var t = g.Theme; float d = g.Ctl.Distance; float n = t.NightAmount;
            Props.Sky(r, t, 0x56a8f2, 0xd8ecff, 0x060c26, 0x1c2c58);
            Props.Stars(r, t, Clock, 420);
            Props.SunMoon(r, t, 1300, 740, Clock, Colors.Rgb(255, 220, 110));
            for (int i = 0; i < 3; i++) Props.Cloud(r, t, Props.Wrap(i * 650 + _cloudX * (1f + i * 0.3f), 2100f) - 250, 760 - i * 40, 0.8f + 0.2f * i);

            // far skyline (parallax x0.3)
            Row(d * 0.3f, 130, 0, (sx, i) =>
            {
                float h = 170 + Hash(i) * 150, w = 100;
                Shapes.RectV(r, sx, 218, w, h, t.Mix(0xa9bdd6, 0x182244), t.Mix(0x8fa7c4, 0x121a38));
            });
            // buildings at road speed, skipping the cross-road gaps
            Row(d, 300, 0, (sx, i) => { if (!NearJunction(i * 300f)) DrawBuilding(r, t, sx, 218, i); });

            // sidewalk + road
            Shapes.Rect(r, 0, 196, Renderer2D.WorldW, 24, t.Mix(0xc4c0b6, 0x40424a));
            Shapes.Rect(r, 0, 192, Renderer2D.WorldW, 5, t.Mix(0x8c8880, 0x24262c));
            Shapes.RectV(r, 0, 24, Renderer2D.WorldW, 168, t.Mix(0x555a62, 0x1c1f26), t.Mix(0x42464e, 0x14161c));
            Props.Dashes(r, d, 108, 70, 50, 5, Colors.Rgb(245, 245, 245, 0.9f));

            int k0 = (int)MathF.Floor((d - FirstStop - 700f) / Spacing);
            for (int k = Math.Max(0, k0); k <= Math.Max(0, k0) + 2; k++)
            {
                float sl = StopLine(k) - d + GameContext.CarScreenX;
                if (sl < -900 || sl > 2200) continue;
                DrawJunction(r, t, g, sl, k);
            }

            Row(d, 560, 0, (sx, i) => { if (!NearJunction(i * 560f + 60)) Props.StreetLight(r, t, sx + 60, 200, 0.95f); });

            // sidewalk pedestrians (reflection when walking left)
            Props.Pedestrian(r, t, _pedA - d + GameContext.CarScreenX, 214, +1f, _walkPhase, Colors.Rgb(214, 70, 70));
            Props.Pedestrian(r, t, _pedB - d + GameContext.CarScreenX, 214, -1f, _walkPhase + 1f, Colors.Rgb(60, 130, 200));

            // other vehicle (independent motion), oncoming in the far lane
            Props.OtherCar(r, t, _otherW - d + GameContext.CarScreenX, 122, -1f, Colors.Rgb(236, 196, 40), _otherWheel);

            g.Dust.Draw(r, n);
            DrawCar(g, GameContext.GroundY);
        }

        private static bool NearJunction(float worldX)
        {
            float m = Props.Wrap(worldX - (FirstStop + 120f), Spacing);
            return m < 380f || m > Spacing - 280f;
        }

        private void DrawBuilding(Renderer2D r, ThemeManager t, float x, float y, int i)
        {
            float w = 220 + Hash(i + 3) * 40, h = 220 + Hash(i) * 200; int rows = (int)(h / 46), cols = (int)(w / 40);
            Color4 wall = t.Mix(Colors.Hex(Hash(i + 1) > 0.5f ? 0xd9c9a8 : 0xb9c4d0), Colors.Hex(Hash(i + 1) > 0.5f ? 0x3a3446 : 0x2a3244));
            Shapes.RectV(r, x, y, w, h, Colors.Mul(wall, 1.05f), Colors.Mul(wall, 0.85f));
            Shapes.Rect(r, x - 4, y + h, w + 8, 8, Colors.Mul(wall, 0.7f));
            Color4 off = t.Mix(Colors.Rgb(120, 160, 200), Colors.Rgb(26, 34, 54));
            Color4 lit = Colors.Lerp(Colors.Rgb(120, 160, 200), Colors.Rgb(255, 214, 120), t.NightAmount);
            Shapes.GridRects(r, x + 10, y + 36, cols, rows - 1, 22, 26, 18, 20, off, lit, 0.45f * t.NightAmount + 0.0f, i);
            Shapes.Rect(r, x + w * 0.5f - 18, y, 36, 42, t.Mix(0x5a4a3a, 0x20181a));
        }

        private void DrawJunction(Renderer2D r, ThemeManager t, GameContext g, float sl, int k)
        {
            float n = t.NightAmount;
            // cross road receding into the background
            Shapes.Quad(r, sl + 150, 190, sl + 470, 190, sl + 400, 330, sl + 220, 330, t.Mix(0x4d525a, 0x1a1d24));
            Shapes.Quad(r, sl + 150, 190, sl + 160, 190, sl + 232, 330, sl + 220, 330, Colors.Rgb(235, 235, 235, 0.7f));
            // zebra crossing (white bars) + stop line
            for (int i = 0; i < 6; i++) Shapes.Rect(r, sl + 24 + i * 19, 30, 11, 156, Colors.Rgb(240, 240, 240, 0.92f));
            Shapes.Rect(r, sl - 6, 30, 10, 156, Colors.White);
            // traffic light pole with mast arm over the road (reference-based)
            float px = sl + 170, py = 206;
            Color4 pole = t.Mix(0x6b727c, 0x262b33);
            Shapes.Quad(r, px - 5, py, px + 5, py, px + 3, py + 250, px - 3, py + 250, pole);
            Shapes.DrawLine(r, px, py + 236, px - 70, py + 252, pole, 6f);
            Shapes.DrawLine(r, px - 70, py + 252, px - 190, py + 252, pole, 6f);
            DrawSignalHead(r, t, px - 190, py + 252 - 80, Traffic.State, n);
            DrawSignalHead(r, t, px + 12, py + 120, Traffic.State, n);
            // sign
            Props.RoadSign(r, t, sl - 90, 200, Colors.Rgb(200, 30, 30));
            // crossing pedestrian (scaled with depth, reflected by direction)
            if (_crossT >= 0f)
            {
                float p = _crossDir > 0 ? _crossT : 1f - _crossT;
                float y = 216 - p * 170f, s = 0.7f + 0.5f * p;
                r.Push(Transformations.Scale(s) * Transformations.Translate(sl + 80, y));
                Props.Pedestrian(r, t, 0, 0, 1f, _walkPhase, Colors.Rgb(240, 170, 40));
                r.Pop();
            }
        }

        private static void DrawSignalHead(Renderer2D r, ThemeManager t, float x, float y, LightState s, float night)
        {
            Shapes.RoundRect(r, x - 18, y, 36, 88, 6, Colors.Rgb(24, 26, 30));
            Shapes.RectOutline(r, x - 18, y, 36, 88, Colors.Rgb(70, 74, 80));
            float[] ly = { y + 70, y + 44, y + 18 };
            Color4[] on = { Colors.Rgb(255, 40, 40), Colors.Rgb(255, 200, 30), Colors.Rgb(40, 230, 90) };
            for (int i = 0; i < 3; i++)
            {
                bool active = (int)s == (i == 0 ? 2 : i == 1 ? 1 : 0);
                Color4 c = active ? on[i] : Colors.Mul(on[i], 0.18f);
                Shapes.DrawCircle(r, x, ly[i], 11, c, 20);
                if (active) Shapes.DrawCircle(r, x, ly[i], 30 + 10 * night, Colors.Alpha(on[i], 0.45f), Colors.Alpha(on[i], 0f), 20);
            }
        }

        public override void DrawOverlay(GameContext g)
        {
            var r = g.R; var tx = g.Text;

            // 1. مستطيل الإشارة (على اليمين)
            // طولنا المستطيل لـ 190 عشان يشيل السطور الأربعة براحة
            float px = 1150, py = 870, w = 380, h = 190;
            Shapes.RoundRect(r, px, py - h, w, h, 12, Colors.Rgb(10, 16, 30, 0.85f));

            // توزيع السطور بمسافات متساوية (الفرق بين كل سطر والتاني 38 بكسل)
            // السطر الأول: 840
            tx.Draw("TRAFFIC LIGHT", px + 20, 840, 0.7f, Colors.Rgb(190, 205, 230));

            string st = Traffic.State == LightState.Red ? "RED" : Traffic.State == LightState.Yellow ? "YELLOW" : "GREEN";
            Color4 sc = Traffic.State == LightState.Red ? Colors.Rgb(255, 80, 80) : Traffic.State == LightState.Yellow ? Colors.Rgb(255, 210, 60) : Colors.Rgb(80, 235, 120);

            // السطر التاني: 800
            tx.Draw(st, px + 20, 800, 0.9f, sc);

            // السطر التالت: 760
            tx.Draw("VIOLATIONS: " + Traffic.Violations, px + 20, 760, 0.6f, Colors.White);

            string msg = Traffic.State == LightState.Red ? "RED LIGHT - STOP" : Traffic.State == LightState.Yellow ? "YELLOW - SLOW DOWN" : "GREEN LIGHT - GO";

            // السطر الرابع: 720 (المستطيل بينتهي عند 680، فده هيدي مساحة أمان 40 بكسل من تحت)
            tx.Draw(msg, px + 20, 720, 0.65f, sc);

            // رسالة التحذير (لو فيه مخالفة)
            if (Traffic.WarningTimer > 0f)
            {
                float boxW = 600, boxH = 60;
                float boxX = 500;
                float boxY = 450;

                // 1. رسم المستطيل الأحمر
                Shapes.RoundRect(r, boxX, boxY, boxW, boxH, 12, Colors.Rgb(150, 15, 20, 0.9f));

                // 2. رسم النص (استخدمنا boxY + 25 عشان يبقى في النص بالظبط)
                tx.Draw("WARNING: RED LIGHT VIOLATION!", boxX + (boxW / 2), boxY + 37, 0.8f, Colors.Rgb(255, 255, 0), true);
            }
        }

    }
}
