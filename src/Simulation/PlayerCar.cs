using OutRun.Config;
using OutRun.Core;

namespace OutRun.Simulation;

public readonly record struct CarFrameEvents(bool Crashed, bool Skidding);

public sealed class PlayerCar
{
    public float X { get; private set; }              // -1.0..+1.0 = larghezza corsia/strada, >1.0 = fuoristrada
    public float Z { get; private set; }              // Posizione assoluta lungo il tracciato
    public float Speed { get; private set; }          // Unità/sec
    public float SteerAngle { get; private set; }     // -1.0..+1.0 per inclinazione/sterzo visivo
    public float CrashCooldown { get; private set; }
    public bool IsOffRoad => MathF.Abs(X) > 1.05f;
    public float SpeedRatio => Math.Clamp(Speed / PhysicsConfig.MaxSpeed, 0f, 1f);
    public int SpeedKmh => (int)(SpeedRatio * 290f);

    public void Reset(float startZ = 0f)
    {
        X = 0f;
        Z = startZ;
        Speed = 0f;
        SteerAngle = 0f;
        CrashCooldown = 0f;
    }

    public CarFrameEvents Update(float dt, InputController input, RoadSegment currentSegment, float trackLength)
    {
        bool crashed = false;
        bool skidding = false;

        if (CrashCooldown > 0f)
            CrashCooldown = MathF.Max(0f, CrashCooldown - dt);

        // Accelerazione / Frenata
        if (input.Accelerate)
        {
            Speed += PhysicsConfig.Acceleration * dt;
        }
        else if (input.Brake)
        {
            if (Speed > 800f && input.Accelerate == false)
                skidding = true;
            Speed += PhysicsConfig.Braking * dt;
        }
        else
        {
            Speed += PhysicsConfig.Deceleration * dt;
        }

        // Sterzo proporzionale alla velocità
        float speedFactor = Math.Clamp(Speed / 6000f, 0.25f, 1.0f);
        float targetSteer = input.Steer;
        SteerAngle = Lerp(SteerAngle, targetSteer, Math.Clamp(dt * 14f, 0f, 1f));

        X += SteerAngle * PhysicsConfig.SteerSpeed * speedFactor * dt;

        // Forza centrifuga in curva
        X -= currentSegment.Curve * SpeedRatio * PhysicsConfig.CentrifugalForce * dt;

        // Effetto fuoristrada
        if (IsOffRoad)
        {
            if (Speed > PhysicsConfig.OffRoadMaxSpeed)
            {
                Speed += PhysicsConfig.OffRoadDecel * dt;
                skidding = true;
            }
        }

        // Limite laterale estremo (barriere esterne)
        const float maxLateral = 1.95f;
        if (MathF.Abs(X) > maxLateral)
        {
            X = MathF.Sign(X) * maxLateral;
            if (Speed > 6000f && CrashCooldown <= 0f)
            {
                Speed *= 0.62f;
                CrashCooldown = 0.45f;
                crashed = true;
            }
        }

        Speed = Math.Clamp(Speed, 0f, PhysicsConfig.MaxSpeed);

        Z += Speed * dt;
        if (trackLength > 0f)
        {
            Z %= trackLength;
            if (Z < 0f) Z += trackLength;
        }

        return new CarFrameEvents(crashed, skidding);
    }

    public void ApplyTrafficImpact()
    {
        Speed *= 0.55f;
        X += X >= 0f ? -0.22f : 0.22f;
        X = Math.Clamp(X, -1.8f, 1.8f);
        CrashCooldown = 0.45f;
    }

    public void SetDemoPosition(float z)
    {
        Z = z;
        X = MathF.Sin(z * 0.00018f) * 0.45f;
        SteerAngle = MathF.Cos(z * 0.00018f) * 0.5f;
        Speed = 11000f;
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;
}