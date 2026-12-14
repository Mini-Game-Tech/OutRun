using OutRun.Config;
using OutRun.Core;
using Raylib_cs;

namespace OutRun.Simulation;

public sealed class WorldSimulation
{
    private readonly TrackBuilder _track = new();
    private readonly PlayerCar _player = new();
    private readonly List<TrafficCar> _traffic = new(24);
    private readonly Random _rng = new(2026);

    public TrackBuilder Track => _track;
    public PlayerCar Player => _player;
    public IReadOnlyList<TrafficCar> Traffic => _traffic;

    public void Reset(DifficultyLevel difficulty)
    {
        _track.Build(difficulty);
        _player.Reset(startZ: 0f);
        SpawnTraffic(difficulty);
    }

    public void UpdateDemoCamera(float demoZ)
    {
        if (_track.Segments.Count == 0)
            _track.Build(DifficultyLevel.Normale);

        float wrapped = _track.WrapZ(demoZ);
        _player.SetDemoPosition(wrapped);

        foreach (TrafficCar car in _traffic)
        {
            car.Update(1f / 60f, _track.TrackLength);
        }
    }

    public CarFrameEvents Update(float dt, InputController input, DifficultyLevel difficulty)
    {
        if (_track.Segments.Count == 0)
            _track.Build(difficulty);

        RoadSegment currentSegment = _track.GetSegmentAtZ(_player.Z);
        CarFrameEvents events = _player.Update(dt, input, currentSegment, _track.TrackLength);

        float trackLen = _track.TrackLength;
        foreach (TrafficCar car in _traffic)
        {
            car.Update(dt, trackLen);

            float dz = ForwardDistance(_player.Z, car.WorldZ, trackLen);
            float dx = MathF.Abs(_player.X - car.LaneX);

            // Collisione ravvicinata su Z e X
            if (dz < 165f && dx < 0.34f && _player.CrashCooldown <= 0f)
            {
                _player.ApplyTrafficImpact();
                // Spinge leggermente l'auto di traffico in avanti per evitare doppie collisioni nello stesso frame
                car.WorldZ = _track.WrapZ(car.WorldZ + 220f);
                events = new CarFrameEvents(Crashed: true, Skidding: events.Skidding);
            }
            else if (dz > 6000f && dz < trackLen * 0.5f)
            {
                // Auto troppo indietro: riposiziona davanti al giocatore
                car.WorldZ = _track.WrapZ(_player.Z + TrackConfig.SegmentLength * (120 + _rng.Next(90)));
            }
        }

        return events;
    }

    private void SpawnTraffic(DifficultyLevel difficulty)
    {
        _traffic.Clear();

        int count = difficulty switch
        {
            DifficultyLevel.Facile => 10,
            DifficultyLevel.Normale => 16,
            DifficultyLevel.ArcadeHard => 22,
            _ => 16
        };

        float[] lanes = [-0.62f, 0f, 0.62f];
        float trackLen = MathF.Max(1f, _track.TrackLength);

        for (int i = 0; i < count; i++)
        {
            TrafficVariant variant = (TrafficVariant)(i % 3);
            Color tint = variant switch
            {
                TrafficVariant.CyanSport => new Color(0, 225, 255, 255),
                TrafficVariant.AmberCoupe => new Color(255, 175, 35, 255),
                _ => new Color(185, 85, 255, 255)
            };

            float baseSpeed = difficulty switch
            {
                DifficultyLevel.Facile => 7500f,
                DifficultyLevel.Normale => 9800f,
                DifficultyLevel.ArcadeHard => 12200f,
                _ => 9800f
            };

            _traffic.Add(new TrafficCar
            {
                Id = i,
                LaneX = lanes[i % lanes.Length],
                WorldZ = ((i + 1) / (float)(count + 1)) * trackLen,
                Speed = baseSpeed + (float)(_rng.NextDouble() * 3500f),
                Variant = variant,
                Tint = tint
            });
        }
    }

    private static float ForwardDistance(float playerZ, float targetZ, float trackLength)
    {
        if (trackLength <= 0f) return float.MaxValue;
        float diff = targetZ - playerZ;
        if (diff < -trackLength * 0.5f) diff += trackLength;
        if (diff > trackLength * 0.5f) diff -= trackLength;
        return diff;
    }
}