namespace OutRun.Config;

public enum DifficultyLevel
{
    Facile,
    Normale,
    ArcadeHard
}

public sealed class GameSettings
{
    public float MasterVolume { get; set; } = 0.8f;
    public bool MusicEnabled { get; set; } = true;
    public bool CrtEffectEnabled { get; set; } = true;
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Normale;
}

public static class PhysicsConfig
{
    public const float MaxSpeed = 28000f;
    public const float Acceleration = 9500f;
    public const float Braking = -22000f;
    public const float Deceleration = -4500f;
    public const float OffRoadDecel = -14000f;
    public const float OffRoadMaxSpeed = 11000f;
    public const float CentrifugalForce = 0.32f;
    public const float SteerSpeed = 2.4f;
}