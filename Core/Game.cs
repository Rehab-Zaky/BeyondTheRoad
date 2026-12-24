using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using BeyondTheRoad.Scenes;
using BeyondTheRoad.UI;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace BeyondTheRoad.Core
{
    /// <summary>
    /// Window + main loop. Separation: OnUpdateFrame = input + simulation (dt seconds), OnRenderFrame = drawing only.
    /// The 1600x900 virtual world is letter-boxed into the window, so resizing never distorts the scene.
    /// </summary>
    public sealed class Game : GameWindow
    {
        private Renderer2D _r;
        private readonly GameContext _g = new GameContext();
        private readonly InputManager _input = new InputManager();
        private readonly SceneManager _scenes = new SceneManager();
        private readonly HUD _hud = new HUD();
        private int _winW, _winH;

        public Game() : base(GameWindowSettings.Default, new NativeWindowSettings
        {
            ClientSize = new OpenTK.Mathematics.Vector2i(1280, 720),
            Title = "BEYOND THE ROAD - An Interactive Car Journey Through Egypt",
            APIVersion = new Version(3, 3),
            Profile = ContextProfile.Core,
            Flags = ContextFlags.ForwardCompatible,   // required for core profile on macOS, harmless elsewhere
        }) { VSync = VSyncMode.On; }

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.ClearColor(0f, 0f, 0f, 1f);
            _r = new Renderer2D();
            _g.R = _r; _g.Text = new TextRenderer(_r);
            _g.Time = new TimeManager(); _g.Theme = new Systems.ThemeManager();
            _g.Car = new Car(); _g.Ctl = new CarController(); _g.Dust = new ParticleSystem();
            _scenes.Start(_g, 0);
            _winW = FramebufferSize.X; _winH = FramebufferSize.Y;
        }

        protected override void OnKeyDown(KeyboardKeyEventArgs e) { base.OnKeyDown(e); _input.OnKeyDown(e.Key, e.IsRepeat); }
        protected override void OnKeyUp(KeyboardKeyEventArgs e) { base.OnKeyUp(e); _input.OnKeyUp(e.Key); }
        protected override void OnFramebufferResize(FramebufferResizeEventArgs e) { base.OnFramebufferResize(e); _winW = e.Width; _winH = e.Height; }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            var t = _g.Time; t.Tick(args.Time);

            if (_input.WasPressed(Keys.Escape)) { Close(); return; }
            if (_input.WasPressed(Keys.Space)) t.Paused = !t.Paused;
            if (_input.WasPressed(Keys.D)) _g.Theme.Toggle();
            if (_input.WasPressed(Keys.R)) { _g.Ctl.ResetMotion(); _scenes.Current.Reset(_g); }
            if (_input.WasPressed(Keys.D1) || _input.WasPressed(Keys.KeyPad1)) _scenes.Request(0);
            if (_input.WasPressed(Keys.D2) || _input.WasPressed(Keys.KeyPad2)) _scenes.Request(1);
            if (_input.WasPressed(Keys.D3) || _input.WasPressed(Keys.KeyPad3)) _scenes.Request(2);
            if (_input.WasPressed(Keys.D4) || _input.WasPressed(Keys.KeyPad4)) _scenes.Request(3);

            _g.Ctl.AcceleratorHeld = _input.IsDown(Keys.Right) && !t.Paused;
            if (!t.Paused)
            {
                if (_input.IsDown(Keys.Right)) _g.Ctl.ChangeTarget(+35f * t.RealDelta);
                if (_input.IsDown(Keys.Left)) _g.Ctl.ChangeTarget(-45f * t.RealDelta);
            }

            _g.Theme.Update(t.RealDelta);                    // theme + fade run on real time
            _scenes.UpdateTransition(_g, t.RealDelta);

            float dt = t.SimDelta;
            _scenes.Current.Update(_g, dt);                  // scenes set SpeedCap (traffic / destination)
            _g.Ctl.Update(dt, t.Paused);
            _g.Dust.Update(dt, _g.Ctl.WorldSpeed);
            _input.EndFrame();
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Viewport(0, 0, _winW, _winH);
            GL.Clear(ClearBufferMask.ColorBufferBit);
            // letter-box 16:9
            float aspect = Renderer2D.WorldW / Renderer2D.WorldH;
            int vw = _winW, vh = (int)(_winW / aspect);
            if (vh > _winH) { vh = _winH; vw = (int)(_winH * aspect); }
            GL.Viewport((_winW - vw) / 2, (_winH - vh) / 2, vw, vh);

            _r.Fade = _scenes.Fade;
            _r.Begin();
            _scenes.Current.Draw(_g);
            _scenes.Current.DrawOverlay(_g);
            _hud.Draw(_g, _scenes.Current.Name, _g.Time.Paused);
            SwapBuffers();
        }

        protected override void OnUnload()
        {
            _r?.Dispose();
            base.OnUnload();
        }
    }
}
