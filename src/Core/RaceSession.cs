using OutRun.Config;

namespace OutRun.Core;

public sealed class RaceSession
{
    public float TimeRemaining { get; private set; }
    public float TotalTimeElapsed { get; private set; }
    public float DistanceTraveled { get; private set; }
    public int Score { get; private set; }
    public int CheckpointStage { get; private set; }
    public float NextCheckpointDistance { get; private set; }
    public float CheckpointBannerTimer { get; private set; }
    public bool IsTimeOut => TimeRemaining <= 0f;

    private const float CheckpointInterval = 180000f;

    public void Reset(DifficultyLevel difficulty)
    {
        TimeRemaining = difficulty switch
        {
            DifficultyLevel.Facile => 75f,
            DifficultyLevel.Normale => 60f,
            DifficultyLevel.ArcadeHard => 48f,
            _ => 60f
        };

        TotalTimeElapsed = 0f;
        DistanceTraveled = 0f;
        Score = 0;
        CheckpointStage = 1;
        NextCheckpointDistance = CheckpointInterval;
        CheckpointBannerTimer = 0f;
    }

    public bool Update(float dt, float speed, DifficultyLevel difficulty)
    {
        TotalTimeElapsed += dt;
        TimeRemaining = MathF.Max(0f, TimeRemaining - dt);

        if (CheckpointBannerTimer > 0f)
            CheckpointBannerTimer = MathF.Max(0f, CheckpointBannerTimer - dt);

        float deltaDist = speed * dt;
        DistanceTraveled += deltaDist;
        Score += (int)(deltaDist * 0.015f);

        if (DistanceTraveled >= NextCheckpointDistance)
        {
            CheckpointStage++;
            NextCheckpointDistance += CheckpointInterval;

            float bonusTime = difficulty switch
            {
                DifficultyLevel.Facile => 32f,
                DifficultyLevel.Normale => 25f,
                DifficultyLevel.ArcadeHard => 20f,
                _ => 25f
            };

            TimeRemaining += bonusTime;
            Score += 2500;
            CheckpointBannerTimer = 2.5f;
            return true; // Segnala checkpoint raggiunto (per suono/effetto)
        }

        return false;
    }
}