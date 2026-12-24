using System;

namespace BeyondTheRoad.Core
{
    /// <summary>
    /// Central clock. Raw frame time (RealDelta) always runs; SimDelta is zero while paused,
    /// so pausing freezes traffic timers, cars, pedestrians, particles... consistently.
    /// All animation multiplies by a delta in SECONDS -> frame-rate independent (req. #5).
    /// </summary>
    public sealed class TimeManager
    {
        public float RealDelta { get; private set; }
        public float SimDelta { get; private set; }
        public float SimTime { get; private set; }   // accumulated un-paused seconds (drives sway, pulse...)
        public bool Paused { get; set; }

        public void Tick(double dt)
        {
            RealDelta = Math.Min((float)dt, 0.1f); // clamp huge hitches (window drag etc.)
            SimDelta = Paused ? 0f : RealDelta;
            SimTime += SimDelta;
        }
        public void ResetSimTime() { SimTime = 0f; }
    }
}
