using System;
using BeyondTheRoad.Scenes;

namespace BeyondTheRoad.Core
{
    /// <summary>
    /// Owns the four scenes (created ONCE, reused) and the fade transition.
    /// Switch policy: theme, car model, controller and speed are preserved; the new scene resets only its own
    /// state (distance, timers, particles) in Enter(). The fade is time-based (0.35 s out, 0.35 s in) and uses real time,
    /// so it also completes while paused.
    /// </summary>
    public sealed class SceneManager
    {
        private readonly IScene[] _scenes = { new OpenRoadScene(), new TrafficScene(), new PyramidsScene(), new UniversityScene() };
        private int _current = -1, _pending = -1; private float _fade; private bool _fadingOut;
        private const float FadeTime = 0.35f;

        public IScene Current => _scenes[_current];
        public int Index => _current;
        public float Fade => _fade;

        public void Start(GameContext g, int index) { _current = index; Current.Enter(g); }

        public void Request(int index)
        {
            if (index == _current || index < 0 || index >= _scenes.Length || _pending >= 0) return;
            _pending = index; _fadingOut = true;
        }

        public void UpdateTransition(GameContext g, float realDt)
        {
            if (_pending < 0) return;
            if (_fadingOut)
            {
                _fade = Math.Min(1f, _fade + realDt / FadeTime);
                if (_fade >= 1f) { _current = _pending; Current.Enter(g); _fadingOut = false; }
            }
            else
            {
                _fade = Math.Max(0f, _fade - realDt / FadeTime);
                if (_fade <= 0f) _pending = -1;
            }
        }
    }
}
