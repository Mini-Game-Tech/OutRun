using Raylib_cs;

namespace OutRun.Simulation;

public enum TrafficVariant
{
    CyanSport,
    AmberCoupe,
    VioletSedan
}

public sealed class TrafficCar
{
    public int Id { get; init; }
    public float LaneX { get; set; }        // -0.65, 0.0, +0.65
    public float WorldZ { get; set; }
    public float Speed { get; set; }
    public TrafficVariant Variant { get; init; }
    public Color Tint { get; init; }

    public void Update(float dt, float trackLength)
    {
        WorldZ += Speed * dt;
        if (trackLength > 0f)
        {
            WorldZ %= trackLength;
            if (WorldZ < 0f) WorldZ += trackLength;
        }
    }
}