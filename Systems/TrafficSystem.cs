using System;
using BeyondTheRoad.Objects;

namespace BeyondTheRoad.Systems
{
    public enum LightState { Green, Yellow, Red }

    /// <summary>
    /// Traffic-light state machine + driving rules (ORIGINAL FEATURE: intelligent traffic simulation).
    ///
    /// RULES (documented for the report):
    ///  RED    : the car must stop before the stop line. Speed is capped with the stopping-distance curve
    ///           v = sqrt(2*a*d) (a = comfortable decel, d = distance to the line), so braking is smooth and
    ///           user acceleration CANNOT override it. If the car is already past the line it may clear the junction.
    ///  YELLOW : if the car can still stop with a comfortable-to-firm deceleration (a_req = v^2/2d <= HardDecel)
    ///           it brakes; otherwise it is "committed" and may clear the junction (no abrupt braking).
    ///  GREEN  : normal user control.
    ///  VIOLATION = an ATTEMPT: red light, car within AttemptDistance of the line, and the user holds the
    ///           accelerator (Right arrow). Counted once per red phase; the car is still prevented from crossing.
    /// Time-based (dt). Durations are configurable fields.
    /// </summary>
    public sealed class TrafficSystem
    {
        public float GreenTime = 8f, YellowTime = 3f, RedTime = 7f;
        public float ComfortDecel = 240f;      // world units / s^2
        public float HardDecel = 380f;         // beyond this the car cannot stop in time
        public float AttemptDistance = 260f;
        public float StopMargin = 4f;

        public LightState State { get; private set; } = LightState.Green;
        public float Timer { get; private set; }
        public int Violations { get; private set; }
        public string Warning = ""; public float WarningTimer;

        private int _committedJunction = int.MinValue;
        private int _attemptJunction = int.MinValue; private bool _attemptCounted;

        public float Duration => State == LightState.Green ? GreenTime : State == LightState.Yellow ? YellowTime : RedTime;

        public void Reset() { State = LightState.Green; Timer = 0; Violations = 0; Warning = ""; WarningTimer = 0; _committedJunction = int.MinValue; _attemptCounted = false; _attemptJunction = int.MinValue; }

        public void Update(float dt)
        {
            Timer += dt;
            if (Timer >= Duration)
            {
                Timer -= Duration;
                State = State == LightState.Green ? LightState.Yellow : State == LightState.Yellow ? LightState.Red : LightState.Green;
                _attemptCounted = false;
            }
            if (WarningTimer > 0) WarningTimer -= dt;
        }

        /// <summary>
        /// Returns the speed cap (km/h) the car must respect for the junction whose stop position (car-centre
        /// world coordinate) is stopCenter. float.MaxValue = unrestricted. forceStop = pedestrian on crossing.
        /// </summary>
        public float ComputeCap(CarController car, float stopCenter, int junctionIndex, bool forceStop, float dt)
        {
            float d = stopCenter - car.Distance;
            if (d < -6f) return float.MaxValue;                          // already past the line: clear the junction
            LightState s = forceStop ? LightState.Red : State;
            if (s == LightState.Green) return float.MaxValue;
            if (_committedJunction == junctionIndex) return float.MaxValue;

            float v = car.WorldSpeed;                                     // u/s
            float dd = Math.Max(d - StopMargin, 0.5f);
            float aReq = v * v / (2f * dd);
            if (aReq > HardDecel && !(forceStop))
            {
                // cannot stop any more: yellow -> committed; red onset while inside the zone behaves the same
                _committedJunction = junctionIndex;
                return float.MaxValue;
            }
            // Track the stopping curve v = sqrt(2*a*d). The distance is evaluated ONE FRAME AHEAD (d - v*dt) so the cap sits
            // just below the current speed and the car decelerates at exactly 'a' (a = comfort, or the firmer a_req if needed).
            float a = Math.Max(ComfortDecel, aReq);
            float dNext = d - StopMargin - v * dt;
            return dNext <= 0.5f ? 0f : CarController.StopCap(dNext, a);
        }

        /// <summary>Counts a violation attempt (once per red phase) and raises the warning text.</summary>
        public void CheckAttempt(CarController car, float stopCenter, int junctionIndex, bool userAccelerating)
        {
            float d = stopCenter - car.Distance;
            if (State == LightState.Red && d >= -6f && d < AttemptDistance && userAccelerating)
            {
                if (!_attemptCounted || _attemptJunction != junctionIndex)
                {
                    Violations++; _attemptCounted = true; _attemptJunction = junctionIndex;
                }
                Warning = "RED LIGHT - STOP"; WarningTimer = 2.2f;
            }
        }
    }
}
