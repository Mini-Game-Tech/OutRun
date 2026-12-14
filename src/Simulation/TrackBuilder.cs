using OutRun.Config;
using Raylib_cs;

namespace OutRun.Simulation;

public sealed class TrackBuilder
{
    private readonly List<RoadSegment> _segments = new(2400);
    private readonly Random _rng = new(1986);

    public IReadOnlyList<RoadSegment> Segments => _segments;
    public float TrackLength => _segments.Count * TrackConfig.SegmentLength;

    public void Build(DifficultyLevel difficulty)
    {
        _segments.Clear();

        float curveIntensity = difficulty switch
        {
            DifficultyLevel.Facile => 0.72f,
            DifficultyLevel.Normale => 1.0f,
            DifficultyLevel.ArcadeHard => 1.28f,
            _ => 1.0f
        };

        float hillIntensity = difficulty switch
        {
            DifficultyLevel.Facile => 0.7f,
            DifficultyLevel.Normale => 1.0f,
            DifficultyLevel.ArcadeHard => 1.25f,
            _ => 1.0f
        };

        // Rettilineo iniziale di partenza
        AddSection(length: 80, enterCurve: 0f, holdCurve: 0f, exitCurve: 0f, deltaElevation: 0f, withScenery: true);

        // Sequenza di tratti arcade variati
        AddSection(110, 0f, 1.8f * curveIntensity, 0f, 1800f * hillIntensity, true);
        AddSection(90, 0f, -2.2f * curveIntensity, 0f, -1400f * hillIntensity, true);
        AddSection(75, 0f, 0f, 0f, 2400f * hillIntensity, true);
        AddSection(130, 0f, 3.1f * curveIntensity, 0f, -1900f * hillIntensity, true);
        AddSection(120, 0f, -2.8f * curveIntensity, 0f, 1600f * hillIntensity, true);
        AddSection(85, 0f, 0f, 0f, -1200f * hillIntensity, true);
        AddSection(140, 0f, -3.6f * curveIntensity, 0f, 2600f * hillIntensity, true);
        AddSection(140, 0f, 3.4f * curveIntensity, 0f, -2200f * hillIntensity, true);
        AddSection(90, 0f, 0f, 0f, 0f, true);

        // Raccordo finale fluido per loop continuo senza scatti
        int blendCount = Math.Min(60, _segments.Count / 4);
        if (_segments.Count > blendCount && blendCount > 0)
        {
            float endY = _segments[^1].ElevationY;
            for (int i = 0; i < blendCount; i++)
            {
                float t = (i + 1) / (float)blendCount;
                float smooth = t * t * (3f - 2f * t);
                int idx = _segments.Count - blendCount + i;
                _segments[idx].ElevationY = Lerp(endY, 0f, smooth);
                _segments[idx].Curve *= (1f - smooth);
            }
        }

        // Assegna coordinate Z e palette alternata a bande (stile Outrun)
        for (int i = 0; i < _segments.Count; i++)
        {
            bool isAltBand = (i / TrackConfig.RumbleLength) % 2 == 1;
            bool isStartLine = i is >= 8 and <= 12;

            RoadSegment seg = _segments[i];
            seg.Index = i;
            seg.WorldZ = i * TrackConfig.SegmentLength;
            seg.Width = TrackConfig.RoadWidth;

            seg.GrassColor = isAltBand
                ? new Color(18, 12, 38, 255)
                : new Color(24, 16, 48, 255);

            seg.RumbleColor = isStartLine
                ? new Color(245, 245, 250, 255)
                : (isAltBand ? new Color(255, 42, 133, 255) : new Color(248, 248, 255, 255));

            seg.RoadColor = isStartLine
                ? new Color(220, 220, 230, 255)
                : (isAltBand ? new Color(46, 44, 68, 255) : new Color(40, 38, 60, 255));

            seg.LaneMarkerColor = isAltBand
                ? new Color(0, 245, 212, 220)
                : Color.Blank;
        }
    }

    private void AddSection(
        int length,
        float enterCurve,
        float holdCurve,
        float exitCurve,
        float deltaElevation,
        bool withScenery)
    {
        float startY = _segments.Count > 0 ? _segments[^1].ElevationY : 0f;
        int enterLen = length / 4;
        int holdLen = length / 2;
        int exitLen = Math.Max(1, length - enterLen - holdLen);

        for (int i = 0; i < length; i++)
        {
            float curve;
            if (i < enterLen)
            {
                float t = i / (float)Math.Max(1, enterLen);
                curve = Lerp(enterCurve, holdCurve, SmoothStep(t));
            }
            else if (i < enterLen + holdLen)
            {
                curve = holdCurve;
            }
            else
            {
                float t = (i - enterLen - holdLen) / (float)exitLen;
                curve = Lerp(holdCurve, exitCurve, SmoothStep(t));
            }

            float elevT = (i + 1) / (float)length;
            float elevY = startY + deltaElevation * SmoothStep(elevT);

            var segment = new RoadSegment
            {
                Curve = curve,
                ElevationY = elevY
            };

            if (withScenery && i > 10)
            {
                PopulateScenery(segment, i);
            }

            _segments.Add(segment);
        }
    }

    private void PopulateScenery(RoadSegment segment, int localIndex)
    {
        if (localIndex % 45 == 0)
        {
            segment.Scenery = SceneryKind.NeonArch;
            segment.SceneryOffsetX = 0f;
            segment.SceneryScale = 1.0f;
            return;
        }

        if (localIndex % 9 == 0)
        {
            bool leftSide = _rng.NextDouble() < 0.5;
            segment.Scenery = leftSide ? SceneryKind.PalmTreeLeft : SceneryKind.PalmTreeRight;
            float jitter = (float)(_rng.NextDouble() * 0.25);
            segment.SceneryOffsetX = leftSide ? -(1.18f + jitter) : (1.18f + jitter);
            segment.SceneryScale = 0.88f + (float)(_rng.NextDouble() * 0.32);
        }
        else if (localIndex % 28 == 0)
        {
            bool leftSide = _rng.NextDouble() < 0.5;
            segment.Scenery = leftSide ? SceneryKind.SynthSignLeft : SceneryKind.SynthSignRight;
            segment.SceneryOffsetX = leftSide ? -1.14f : 1.14f;
            segment.SceneryScale = 1.0f;
        }
    }

    public RoadSegment GetSegmentAtZ(float worldZ)
    {
        if (_segments.Count == 0)
            throw new InvalidOperationException("TrackBuilder must be built before querying segments.");

        float wrappedZ = WrapZ(worldZ);
        int idx = (int)(wrappedZ / TrackConfig.SegmentLength) % _segments.Count;
        return _segments[idx];
    }

    public float WrapZ(float z)
    {
        float len = TrackLength;
        if (len <= 0f) return 0f;
        float mod = z % len;
        return mod < 0f ? mod + len : mod;
    }

    private static float SmoothStep(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;
}