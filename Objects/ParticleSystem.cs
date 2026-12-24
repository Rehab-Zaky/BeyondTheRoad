using System;
using BeyondTheRoad.Graphics;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Objects
{
    /// <summary>
    /// Dust particles (original feature): position, velocity, lifetime, alpha and size per particle.
    /// Each particle is a circle (triangle fan) that GROWS (scale) and fades out; time-based (dt).
    /// Fixed pool, no allocations during play.
    /// </summary>
    public sealed class ParticleSystem
    {
        private struct P { public float X, Y, VX, VY, Life, MaxLife, Size; public bool Alive; }
        private readonly P[] _p = new P[160];
        private readonly Random _rng = new Random(7);
        private int _next;
        public Color4 Tint = Colors.Rgb(214, 186, 140);

        public void Emit(float x, float y, float speedKmh)
        {
            int i = _next; _next = (_next + 1) % _p.Length;
            float k = Math.Clamp(speedKmh / 120f, 0f, 1f);
            _p[i] = new P
            {
                X = x, Y = y, Alive = true,
                VX = -(40f + 120f * k) - (float)_rng.NextDouble() * 40f,
                VY = 20f + (float)_rng.NextDouble() * 50f,
                Life = 0f, MaxLife = 0.9f + (float)_rng.NextDouble() * 0.7f, Size = 5f + (float)_rng.NextDouble() * 6f
            };
        }

        public void Update(float dt, float worldSpeed)
        {
            for (int i = 0; i < _p.Length; i++)
            {
                if (!_p[i].Alive) continue;
                _p[i].Life += dt;
                if (_p[i].Life >= _p[i].MaxLife) { _p[i].Alive = false; continue; }
                _p[i].X += (_p[i].VX) * dt;
                _p[i].Y += _p[i].VY * dt;
                _p[i].VY *= (1f - 0.8f * dt);
            }
        }

        public void Clear() { for (int i = 0; i < _p.Length; i++) _p[i].Alive = false; }

        public void Draw(Renderer2D r, float nightDim)
        {
            for (int i = 0; i < _p.Length; i++)
            {
                if (!_p[i].Alive) continue;
                float t = _p[i].Life / _p[i].MaxLife;
                float a = 0.5f * (1f - t);
                float s = _p[i].Size * (1f + 2.2f * t);
                Color4 c = Colors.Mul(Colors.Alpha(Tint, a), 1f - 0.6f * nightDim);
                Shapes.DrawCircle(r, _p[i].X, _p[i].Y, s, c, Colors.Alpha(c, 0f), 12);
            }
        }
    }
}
