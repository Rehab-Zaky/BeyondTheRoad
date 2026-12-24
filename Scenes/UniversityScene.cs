using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using BeyondTheRoad.Systems;
using BeyondTheRoad.UI;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Scenes
{
    /// <summary>
    /// Scene 4 - Minia University / Faculty of Computers and Information.
    /// The FACULTY FACADE is reconstructed from the supplied photograph: concrete frame, strip windows in 4 bays per floor,
    /// brick-red panels under the windows, wall-mounted air-conditioners, three flags, white entrance canopy, blue sign
    /// with Arabic + English name, glazed doors with a red cabinet, wide dark-red steps, barred windows and graffiti plinths.
    /// The campus GATE and trees are APPROXIMATIONS (no photo supplied). Facade geometry is positioned in photo pixels
    /// and mapped with PX()/PY() (scale 0.95), so proportions follow the picture.
    /// Moving objects: clouds, students (two speeds), flags (shear), AC fans (rotation), scrolling campus at road speed, dust.
    /// Destination: car stops smoothly at the entrance (speed cap = sqrt(2ad)), then the banner appears.
    /// </summary>
    public sealed class UniversityScene : SceneBase
    {
        public override string Name => "MINIA UNIVERSITY";
        private const float DestCenter = 5200f, S = 0.95f, BaseY = 262f, PhotoGround = 505f;
        private const float F0 = DestCenter - 540f * S;   // world x of the facade's left edge (entrance centred on photo x=540)
        private const float GateX = 1900f;

        private float _cloudX, _stu1, _stu2, _walk, _dustAcc, _arriveT; private bool _arrived;
        public bool Arrived => _arrived;

        public override void Enter(GameContext g) { Reset(g); }
        public override void Reset(GameContext g)
        {
            g.Ctl.Distance = 0; Clock = 0; _cloudX = 0; _stu1 = 800; _stu2 = 3200; _arrived = false; _arriveT = 0; g.Dust.Clear();
        }

        private static float PX(float px) => F0 + px * S;
        private static float PY(float py) => BaseY + (PhotoGround - py) * S;

        public override void Update(GameContext g, float dt)
        {
            Clock += dt; _cloudX += 9f * dt; _walk += dt * 6f; _stu1 += 50f * dt; _stu2 -= 75f * dt;
            float d = DestCenter - g.Ctl.Distance;
            g.Ctl.SpeedCap = CarController.StopCap(d - 2f, 240f);      // smooth stop at the destination
            if (d <= 2.5f) g.Ctl.SpeedCap = 0f;
            if (!_arrived && g.Ctl.Distance > DestCenter - 8f && g.Ctl.CurrentSpeed < 0.6f) _arrived = true;
            if (_arrived) _arriveT = Math.Min(1f, _arriveT + dt * 1.5f);
            EmitDust(g, GameContext.GroundY, dt, ref _dustAcc, 8f);
        }

        public override void Draw(GameContext g)
        {
            var r = g.R; var t = g.Theme; float d = g.Ctl.Distance; float n = t.NightAmount;
            float cam = GameContext.CarScreenX - d;      // world -> screen x offset
            Props.Sky(r, t, 0x4aa4f0, 0xd4ecff, 0x050a24, 0x1c2a58);
            Props.Stars(r, t, Clock, 420);
            Props.SunMoon(r, t, 1350, 780, Clock, Colors.Rgb(255, 214, 100));
            for (int i = 0; i < 3; i++) Props.Cloud(r, t, Props.Wrap(i * 720 + _cloudX * (0.9f + 0.3f * i), 2300f) - 300, 800 - i * 40, 0.8f + 0.2f * i);
            Props.Ridge(r, 232, 70, 240, d * 0.06f, 3.7f, t.Mix(0x86b28a, 0x12241f), t.Mix(0xa4c8a2, 0x182c26));

            // campus: lawn, trees and lights at road speed
            Shapes.RectV(r, 0, 200, Renderer2D.WorldW, 60, t.Mix(0x62b05a, 0x113322), t.Mix(0x4a9a48, 0x0c2618));
            Row(d, 300, 40, (sx, i) => { float wx = sx + d; if (wx < F0 - 60 || wx > F0 + 1100) Props.Tree(r, t, sx, 236 + Hash(i) * 14, 0.9f + Hash(i + 4) * 0.4f, Clock, i); });
            DrawGate(r, g, t, GateX + cam);
            DrawFacade(r, g, t, cam);

            // pavement + road
            Shapes.Rect(r, 0, 196, Renderer2D.WorldW, 30, t.Mix(0xc9c4b8, 0x40424a));
            Row(d, 40, 0, (sx, i) => Shapes.Rect(r, sx, 196, 2, 30, t.Mix(0xa8a398, 0x30323a)));     // paving joints
            Shapes.Rect(r, 0, 192, Renderer2D.WorldW, 5, t.Mix(0x8c8880, 0x24262c));
            Shapes.RectV(r, 0, 24, Renderer2D.WorldW, 168, t.Mix(0x575c64, 0x1c1f26), t.Mix(0x444850, 0x14161c));
            Props.Dashes(r, d, 108, 70, 50, 5, Colors.Rgb(245, 245, 245, 0.9f));
            Shapes.Rect(r, 0, 184, Renderer2D.WorldW, 4, Colors.Rgb(240, 240, 240, 0.8f));
            // destination parking marker
            float dm = DestCenter + cam;
            Shapes.Rect(r, dm - 190, 36, 380, 4, Colors.Rgb(255, 214, 60, 0.85f));

            Row(d, 560, 120, (sx, i) => { float wx = sx + d; if (wx < F0 - 80 || wx > F0 + 1000) Props.StreetLight(r, t, sx, 200, 0.9f); });
            // parked cars + students
            Props.OtherCar(r, t, 2750 + cam, 206, 1f, Colors.Rgb(60, 130, 190), 0);
            Props.OtherCar(r, t, 3350 + cam, 206, 1f, Colors.Rgb(230, 230, 232), 0);
            Props.Pedestrian(r, t, _stu1 + cam, 226, +1f, _walk, Colors.Rgb(220, 90, 70));
            Props.Pedestrian(r, t, _stu2 + cam, 226, -1f, _walk + 2f, Colors.Rgb(70, 150, 90));
            Props.Pedestrian(r, t, 4300 + cam, 232, -1f, _walk + 1f, Colors.Rgb(90, 90, 200));

            g.Dust.Draw(r, n);
            DrawCar(g, GameContext.GroundY);
        }

        // ---------------------------------------------------------------- facade (photo-based)
        private void Box(Renderer2D r, float x0, float y0, float x1, float y1, Color4 c)
            => Shapes.Rect(r, PX(x0), PY(y1), (x1 - x0) * S, (y1 - y0) * S, c);

        private void DrawFacade(Renderer2D r, GameContext g, ThemeManager t, float cam)
        {
            float sxOff = cam;                              // facade drawn in world coordinates -> shift with cam
            if (F0 + cam > 1700 || F0 + cam + 1100 * S < -100) return;
            r.Push(Transformations.Translate(sxOff, 0));
            float n = t.NightAmount;
            Color4 wall = t.Mix(0xd9ceb2, 0x3c3a48), wallShade = t.Mix(0xc2b698, 0x2e2c3a);
            Color4 brick = t.Mix(0xb5775c, 0x38262c), brickLine = t.Mix(0x9a6048, 0x2a1c22);
            Color4 frame = t.Mix(0xaeb6bf, 0x3a404c);
            Color4 glassDay = t.Mix(0x8db4d8, 0x182234);
            Color4 glassLit = Colors.Lerp(Colors.Rgb(141, 180, 216), Colors.Rgb(255, 212, 130), n);

            // concrete frame behind everything
            Box(r, -20, -60, 1100, 505, wall); // شيلنا white وضفنا r
                                               // floors A, B, C (above the canopy): beams, bays, bricks, windows
            for (int fl = 0; fl < 3; fl++)
            {
                float off = fl * 140f;
                float winTop = 250 - off, winBot = 305 - off, brTop = 310 - off, brBot = 354 - off, beamTop = 356 - off, beamBot = 380 - off;
                Box(r, -20, beamTop, 1100, beamBot, Colors.Mul(wall, 1.08f));                  // white-ish beam
                Box(r, -20, beamBot - 4, 1100, beamBot, wallShade);
                for (int j = -1; j < 4; j++)
                {
                    float bx = 70 + 245f * j, bw = 200;
                    Box(r, bx, brTop, bx + bw, brBot, brick);                                  // brick panel
                    for (int l = 1; l < 5; l++) Box(r, bx, brTop + l * 8.5f, bx + bw, brTop + l * 8.5f + 1, brickLine);
                    // strip window: frame + 4 panes with mid mullion
                    Box(r, bx, winTop, bx + bw, winBot, frame);
                    bool lit = Hash(fl * 31 + j * 7 + 3) < 0.7f;
                    for (int p = 0; p < 4; p++)
                    {
                        float px0 = bx + 4 + p * 49, px1 = px0 + 45;
                        Color4 gc = lit ? Colors.Lerp(glassDay, glassLit, n) : glassDay;
                        Box(r, px0, winTop + 4, px1, (winTop + winBot) * 0.5f - 1, gc);
                        Box(r, px0, (winTop + winBot) * 0.5f + 1, px1, winBot - 4, Colors.Mul(gc, 0.92f));
                    }
                }
                // darker piers between bays
                for (int j = -1; j < 4; j++) Box(r, 70 + 245f * j + 200, winTop, 70 + 245f * (j + 1), brBot, wallShade);
            }
            // air-conditioners (rotating fan blades = ROTATION transform)
            DrawAC(r, t, 345, 188, 0); DrawAC(r, t, 590, 188, 1); DrawAC(r, t, 870, 188, 2);
            DrawAC(r, t, 345, 46, 3); DrawAC(r, t, 590, 330, 4); DrawAC(r, t, 360, 338, 5); DrawAC(r, t, 915, 330, 6);

            // flags (SHEAR sway): yellow, Egypt (red-white-black), white
            DrawFlag(r, t, 395, 305, Colors.Rgb(236, 196, 20), Colors.Rgb(236, 196, 20), Colors.Rgb(236, 196, 20), 0f);
            DrawFlag(r, t, 545, 305, Colors.Rgb(206, 17, 38), Colors.White, Colors.Black, 1.3f);
            DrawFlag(r, t, 700, 305, Colors.Rgb(244, 244, 244), Colors.Rgb(244, 244, 244), Colors.Rgb(230, 230, 230), 2.2f);

            // ground floor: plinth walls, barred windows, graffiti panels, pillars, door area
            Box(r, -20, 405, 1100, 505, wall);
            Box(r, 45, 428, 262, 482, Colors.Rgb(30, 32, 36)); Box(r, 820, 428, 1022, 482, Colors.Rgb(30, 32, 36));
            for (float gx = 50; gx < 262; gx += 14) Box(r, gx, 428, gx + 3, 482, Colors.Rgb(120, 124, 130));
            for (float gx = 826; gx < 1022; gx += 14) Box(r, gx, 428, gx + 3, 482, Colors.Rgb(120, 124, 130));
            Box(r, 55, 452, 262, 505, t.Mix(0x2a2c30, 0x121418)); Box(r, 820, 452, 1022, 505, t.Mix(0x2a2c30, 0x121418));
            DrawGraffiti(r, t, 70, 470, 0); DrawGraffiti(r, t, 840, 470, 1);
            Box(r, 12, 395, 42, 505, Colors.Rgb(236, 236, 236)); Box(r, 12, 398, 42, 432, Colors.Rgb(196, 40, 40)); Box(r, 12, 470, 42, 505, Colors.Rgb(20, 20, 24));
            Box(r, 1030, 395, 1070, 505, Colors.Rgb(236, 236, 236)); Box(r, 1030, 398, 1070, 432, Colors.Rgb(196, 40, 40)); Box(r, 1030, 470, 1070, 505, Colors.Rgb(20, 20, 24));
            // entrance doors (dark glass with grid) + central pillar + red cabinet
            Color4 door = t.Mix(0x1c2230, 0x07090e);
            Box(r, 300, 395, 770, 505, door);
            Color4 dgrid = Colors.Lerp(Colors.Rgb(90, 98, 110), Colors.Rgb(255, 205, 120), n * 0.7f);

            for (float gx = 306; gx < 528; gx += 30) Box(r, gx, 400, gx + 2, 500, dgrid); // صلحت السطر اللي كان متقطع هنا
            for (float gx = 556; gx < 668; gx += 28) Box(r, gx, 400, gx + 2, 500, dgrid);

            Box(r, 300, 440, 530, 443, dgrid); Box(r, 552, 440, 670, 443, dgrid);
            Box(r, 530, 395, 552, 505, wallShade);
            Box(r, 676, 400, 745, 505, Colors.Rgb(176, 24, 28)); Box(r, 690, 420, 732, 470, Colors.Rgb(226, 226, 230));
            Box(r, 776, 395, 812, 505, wall);

            // canopy slab (white) + shadow beneath
            Box(r, 255, 375, 822, 392, Colors.Rgb(236, 236, 238)); Box(r, 255, 392, 822, 402, Colors.Alpha(Colors.Black, 0.35f));

            // faculty sign (blue) with logos + Arabic and English text
            float sx0 = PX(388), sx1 = PX(690), sy0 = PY(372), sy1 = PY(312);
            Shapes.RoundRect(r, sx0 - 3, sy0 - 3, sx1 - sx0 + 6, sy1 - sy0 + 6, 5, Colors.Rgb(240, 240, 240));
            Shapes.RoundRect(r, sx0, sy0, sx1 - sx0, sy1 - sy0, 4, t.Mix(0x2a2d93, 0x161854));
            Shapes.DrawCircle(r, sx0 + 28, (sy0 + sy1) / 2, 19, Colors.White, 24);
            Shapes.DrawCircle(r, sx0 + 28, (sy0 + sy1) / 2, 14, Colors.Rgb(232, 140, 40), Colors.Rgb(200, 100, 30), 20);
            Shapes.DrawCircle(r, sx1 - 28, (sy0 + sy1) / 2, 19, Colors.White, 24);
            Shapes.DrawCircle(r, sx1 - 28, (sy0 + sy1) / 2, 14, Colors.Rgb(30, 50, 150), 20);
            Shapes.Ring(r, sx1 - 28, (sy0 + sy1) / 2, 9, Colors.Rgb(230, 80, 80), 16);

            float sw = sx1 - sx0;
            g.Text.DrawArabicFaculty(sx0 + sw * 0.5f - FontData.ArabicWidth * 0.30f * 0.5f, sy1 - 5, 0.30f, Colors.Rgb(255, 240, 200));
            g.Text.Draw("Faculty of Computers and Information", sx0 + sw * 0.5f, sy1 - 30, 0.95f, Colors.White, true);

            // steps (5 treads, dark red-brown) + ramp rail on the left
            for (int s = 0; s < 5; s++)
            {
                Box(r, 110 - s * 4, 505 + s * 9, 985 + s * 4, 505 + s * 9 + 9, t.Mix(s % 2 == 0 ? 0x6e3b36 : 0x5a2f2c, 0x24141a));
                Box(r, 110 - s * 4, 505 + s * 9, 985 + s * 4, 505 + s * 9 + 2, t.Mix(0x8c5a50, 0x38242a));
            }

            Shapes.DrawLine(r, PX(-20), PY(470), PX(150), PY(520), Colors.Rgb(120, 124, 130), 3f);
            Shapes.DrawLine(r, PX(-20), PY(500), PX(150), PY(550), Colors.Rgb(120, 124, 130), 3f);

            // warm light pooling from doors at night
            if (n > 0.01f) Shapes.DrawEllipse(r, PX(540), PY(520), 340, 40, Colors.Rgb(255, 214, 140, 0.35f * n), Colors.Rgb(255, 214, 140, 0f), 24);

            r.Pop();
        }

        private void DrawAC(Renderer2D r, ThemeManager t, float px, float py, int idx)
        {
            float x = PX(px), y = PY(py) , w = 38 * S, h = 30 * S;
            Shapes.RoundRect(r, x, y, w, h, 3, t.Mix(0xf2f2f2, 0x6a6e78));
            Shapes.DrawCircle(r, x + w / 2, y + h / 2, h * 0.38f, t.Mix(0xd0d4d8, 0x464a54), 16);
            r.Push(Transformations.Rotate(Clock * (4f + idx * 0.7f)) * Transformations.Translate(x + w / 2, y + h / 2));   // spinning fan
            for (int b = 0; b < 4; b++) { float a = b * MathHelper.PiOver2; Shapes.DrawLine(r, 0, 0, MathF.Cos(a) * h * 0.34f, MathF.Sin(a) * h * 0.34f, t.Mix(0x707478, 0x2a2c34), 2f); }
            r.Pop();
        }

        private void DrawFlag(Renderer2D r, ThemeManager t, float px, float py, Color4 c1, Color4 c2, Color4 c3, float phase)
        {
            float x = PX(px), y = PY(py);
            Shapes.DrawLine(r, x, y, x, y - 14, Colors.Rgb(90, 90, 96), 2f);
            float k = 0.25f * MathF.Sin(Clock * 2f + phase);
            // flag hangs downward from its pole top; shear x' = x + k*y (about the hang point)
            r.Push(Transformations.ShearX(k) * Transformations.Translate(x, y - 6));
            float w = 14, h = 62; // narrow hanging cloth
            Shapes.Rect(r, 0, -h, w, h * 0.34f, c3);
            Shapes.Rect(r, 0, -h + h * 0.34f, w, h * 0.33f, c2);
            Shapes.Rect(r, 0, -h + h * 0.67f, w, h * 0.33f, c1);
            r.Pop();
        }

        private void DrawGraffiti(Renderer2D r, ThemeManager t, float px, float py, int v)
        {
            Color4 c = t.Mix(Colors.Rgb(220, 226, 232), Colors.Rgb(110, 116, 130));
            for (int i = 0; i < 6; i++)
            {
                float x = px + i * 28 + (v == 0 ? 0 : 6);
                Shapes.DrawLine(r, PX(x), PY(py - 8 + (i % 2) * 14), PX(x + 18), PY(py + 18 - (i % 3) * 8), c, 3.5f);
                Shapes.DrawLine(r, PX(x + 18), PY(py + 18 - (i % 3) * 8), PX(x + 26), PY(py - 6), c, 3.5f);
            }
        }

        // ---------------------------------------------------------------- campus gate (approximation)
        private void DrawGate(Renderer2D r, GameContext g, ThemeManager t, float sx)
        {
            if (sx < -500 || sx > 2100) return;
            Color4 stone = t.Mix(0xd8ceb6, 0x3c3a48), dark = t.Mix(0xb4a888, 0x2a2836);
            Shapes.RectV(r, sx, 226, 70, 250, stone, dark);          // left pylon
            Shapes.RectV(r, sx + 560, 226, 70, 250, stone, dark);   // right pylon
            Shapes.Rect(r, sx - 8, 470, 86, 16, dark); Shapes.Rect(r, sx + 552, 470, 86, 16, dark);
            Shapes.RoundRect(r, sx + 70, 400, 490, 86, 6, t.Mix(0x2a2d93, 0x161854));     // beam with name
            g.Text.Draw("MINIA UNIVERSITY", sx + 315, 468, 2.4f, Colors.White, true);
            // gate bars (lines) + small side wall
            for (float x = sx + 76; x < sx + 556; x += 20) Shapes.DrawLine(r, x, 226, x, 398, t.Mix(Colors.Rgb(40, 44, 50), Colors.Rgb(14, 16, 20)), 3f);
        }

        public override void DrawOverlay(GameContext g)
        {
            var r = g.R; var tx = g.Text;
            float rem = Math.Max(0f, (DestCenter - g.Ctl.Distance) / 10f);

            // 1. لوحة المسافة / الوصول (فوق يمين)
            // وسعنا المستطيل لـ 480، وبدأناه من 1080 عشان النص الطويل ياخد راحته
            float px = 1080, py = 820, w = 480, h = 70;
            Shapes.RoundRect(r, px, py, w, h, 12, Colors.Rgb(10, 16, 30, 0.85f));

            // النص الأول (المسافة أو ARRIVED) - صغرنا الخط لـ 0.8f وحطيناه في نص المستطيل
            tx.Draw(_arrived ? "ARRIVED" : "DISTANCE TO FACULTY: " + (int)rem + " m", px + (w / 2), py + 45, 0.8f, Colors.Rgb(220, 230, 250), true);

            // النص التاني (Press R) - صغرناه لـ 0.65f ونزلناه شوية عشان يبان جوه المستطيل
            tx.Draw("Press R to drive again", px + (w / 2), py + 15, 0.65f, Colors.Rgb(150, 165, 195), true);

            // 2. لوحة الوصول (في النص)
            if (_arrived)
            {
                float a = _arriveT;

                // المستطيل الكبير في النص (سيبنا ده زي ما هو لأنه ظبط في الصورة الأولى)
                Shapes.RoundRect(r, 350, 380, 900, 220, 18, Colors.Rgb(10, 16, 36, 0.85f * a));

                tx.Draw("DESTINATION REACHED", 800, 540, 1.4f, Colors.Rgb(120, 240, 160, a), true);
                tx.Draw("FACULTY OF COMPUTERS AND INFORMATION", 800, 480, 0.75f, Colors.Rgb(255, 255, 255, a), true);
                tx.Draw("MINIA UNIVERSITY", 800, 420, 1.2f, Colors.Rgb(255, 214, 90, a), true);
            }
        }
    }
}
