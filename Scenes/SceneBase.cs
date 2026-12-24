using System;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Scenes
{
    /// <summary>Shared helpers: parallax layer loops, the shared car draw call, dust emission.</summary>
    public abstract class SceneBase : IScene
    {
        public abstract string Name { get; }
        public abstract void Enter(GameContext g);
        public abstract void Reset(GameContext g);
        public abstract void Update(GameContext g, float dt);
        public abstract void Draw(GameContext g);
        public virtual void DrawOverlay(GameContext g) { }

        protected float Clock;   // scene animation clock (advances only when not paused)

        public static float Hash(int i)
        {
            uint h = (uint)i * 2654435761u; h ^= h >> 15; h *= 0x85ebca6bu; h ^= h >> 13;
            return (h % 10000) / 10000f;
        }

        /// <summary>
        /// Calls draw(screenX, index) for every item of an endless row spaced by `period` world units that
        /// scrolls with `scroll` (= distance * parallaxFactor).
        /// </summary>
        protected static void Row(float scroll, float period, float xOffset, Action<float, int> draw)
        {
            int first = (int)MathF.Floor(scroll / period);
            int n = (int)(Renderer2D.WorldW / period) + 3;
            for (int i = first - 1; i < first + n; i++) draw(i * period - scroll + xOffset, i);
        }

        /// <summary>Draws THE shared car with the scene-independent model; only runtime state is passed.</summary>
        protected void DrawCar(GameContext g, float groundY)
        {
            var c = g.Ctl;
            float bounce = c.CurrentSpeed > 1f ? MathF.Sin(Clock * 18f) * 0.6f * Math.Min(1f, c.CurrentSpeed / 60f) : 0f;
            bool braking = c.State == DrivingState.Braking || c.State == DrivingState.Stopped;
            g.R.Push(Transformations.Translate(GameContext.CarScreenX, groundY + bounce));
            g.Car.Draw(g.R, g.Theme, c.WheelRotation, braking, Clock);
            g.R.Pop();
        }

        protected void EmitDust(GameContext g, float groundY, float dt, ref float accum, float rate)
        {
            if (g.Ctl.CurrentSpeed < 8f) return;
            accum += dt * rate * (g.Ctl.CurrentSpeed / 60f);
            while (accum >= 1f)
            {
                accum -= 1f;
                g.Dust.Emit(GameContext.CarScreenX - 150f, groundY + 6f, g.Ctl.CurrentSpeed);
            }
        }
    }
}
