namespace OutRun.Config;

public static class TrackConfig
{
    public const int SegmentLength = 200;
    public const int RoadWidth = 2000;
    public const int RumbleLength = 3;
    public const int DrawDistance = 260;
    public const float FieldOfView = 100f;
    public const float CameraHeight = 1000f;
    public static float CameraDepth => 1.0f / MathF.Tan((FieldOfView * 0.5f) * (MathF.PI / 180f));
}