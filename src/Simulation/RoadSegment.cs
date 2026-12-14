using Raylib_cs;

namespace OutRun.Simulation;

public enum SceneryKind
{
    PalmTreeLeft,
    PalmTreeRight,
    SynthSignLeft,
    SynthSignRight,
    NeonArch
}

public readonly record struct ProjectedPoint(
    float ScreenX,
    float ScreenY,
    float ScreenW,
    float Scale,
    bool IsClipped);

public sealed class RoadSegment
{
    public int Index { get; set; }
    public float WorldZ { get; set; }
    public float Curve { get; set; }
    public float ElevationY { get; set; }
    public float Width { get; set; }

    public Color RoadColor { get; set; }
    public Color RumbleColor { get; set; }
    public Color GrassColor { get; set; }
    public Color LaneMarkerColor { get; set; }

    public SceneryKind? Scenery { get; set; }
    public float SceneryOffsetX { get; set; } // -1.5..+1.5 in unità di semi-larghezza strada
    public float SceneryScale { get; set; } = 1.0f;

    // Dati proiettati nel frame corrente
    public ProjectedPoint NearProjection { get; set; }
    public ProjectedPoint FarProjection { get; set; }
    public float MaxDrawnY { get; set; }
}