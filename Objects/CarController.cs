using System;

namespace BeyondTheRoad.Objects
{
    public enum DrivingState { Driving, Braking, Stopped, Paused }

    /// <summary>
    /// The ONE movement implementation shared by all four scenes.
    /// Units: speed in km/h, distance in world units. 1 km/h = UnitsPerKmh world units per second.
    /// The user changes TargetSpeed; CurrentSpeed follows it gradually (acceleration / braking rates).
    /// A scene may impose SpeedCap (km/h) - e.g. traffic light or destination - which always wins over input.
    /// </summary>
    public sealed class CarController
    {
        public const float UnitsPerKmh = 5.5f;
        public const float WheelRadius = 24f;

        public float MaxSpeed = 120f, MinSpeed = 0f;
        public float Acceleration = 22f;          // km/h per second
        public float BrakingDeceleration = 40f;   // km/h per second (user braking)
        public float TargetSpeed;
        public float CurrentSpeed;
        public float SpeedCap = float.MaxValue;   // set each frame by the scene
        public float Distance;                    // total travelled world units in this scene
        public float WheelRotation;               // radians, linked to distance: angle = dist / radius
        public DrivingState State = DrivingState.Stopped;
        public bool AcceleratorHeld;              // user pressing Right (used by the traffic rules)

        public float WorldSpeed => CurrentSpeed * UnitsPerKmh;

        public void ChangeTarget(float deltaKmh) { TargetSpeed = Math.Clamp(TargetSpeed + deltaKmh, MinSpeed, MaxSpeed); }

        public void Update(float dt, bool paused)
        {
            if (paused) { State = DrivingState.Paused; return; }

            float target = Math.Min(TargetSpeed, SpeedCap);
            if (CurrentSpeed < target) CurrentSpeed = Math.Min(target, CurrentSpeed + Acceleration * dt);
            else if (CurrentSpeed > target) CurrentSpeed = Math.Max(target, CurrentSpeed - BrakingDeceleration * dt);
            // A cap that tightens faster than the comfortable braking rate is enforced directly
            // (the cap itself is a smooth sqrt(2ad) curve, so the result stays smooth).
            if (CurrentSpeed > SpeedCap) CurrentSpeed = Math.Max(0f, SpeedCap);
            if (CurrentSpeed < 0.05f) CurrentSpeed = 0f;

            float move = WorldSpeed * dt;
            Distance += move;
            WheelRotation += move / WheelRadius;       // rolling without slipping: dθ = ds / r

            if (CurrentSpeed <= 0.05f) State = DrivingState.Stopped;
            else if (CurrentSpeed > target + 0.3f || (CurrentSpeed > TargetSpeed + 0.3f)) State = DrivingState.Braking;
            else State = DrivingState.Driving;
        }

        /// <summary>Largest speed (km/h) from which the car can still stop within distance d using decel a (km/h per s... in u/s²).</summary>
        public static float StopCap(float distanceUnits, float decelUnitsPerS2)
        {
            if (distanceUnits <= 0f) return 0f;
            return MathF.Sqrt(2f * decelUnitsPerS2 * distanceUnits) / UnitsPerKmh;
        }

        public void ResetMotion() { CurrentSpeed = 0f; TargetSpeed = 0f; Distance = 0f; State = DrivingState.Stopped; SpeedCap = float.MaxValue; }
    }
}
