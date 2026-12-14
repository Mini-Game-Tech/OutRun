using OutRun.Config;
using OutRun.Simulation;
using Raylib_cs;
using System.Numerics;

namespace OutRun.Rendering;

public sealed class RoadRenderResult
{
    public float MaxY { get; set; } = DisplayConfig.ScreenHeight;
    public float CurveAccumulator { get; set; }
    public int CameraSegmentIndex { get; set; }
}

public sealed class RoadRenderer
{
    public RoadRenderResult Render(TrackBuilder track, PlayerCar player)
    {
        var result = new RoadRenderResult();
        IReadOnlyList<RoadSegment> segments = track.Segments;
        if (segments.Count == 0) return result;

        int screenW = DisplayConfig.ScreenWidth;
        int screenH = DisplayConfig.ScreenHeight;
        float halfW = screenW * 0.5f;
        float horizon = screenH * 0.52f;
        float camDepth = TrackConfig.CameraDepth;

        int baseIndex = (int)(MathF.Floor(player.Z / TrackConfig.SegmentLength)) % segments.Count;
        if (baseIndex < 0) baseIndex += segments.Count;
        result.CameraSegmentIndex = baseIndex;

        float basePercent = (player.Z % TrackConfig.SegmentLength) / TrackConfig.SegmentLength;
        if (basePercent < 0) basePercent += 1f;

        RoadSegment baseSeg = segments[baseIndex];
        float playerY = baseSeg.ElevationY + TrackConfig.CameraHeight;

        float maxY = screenH;
        float x = 0f;
        float dx = -(baseSeg.Curve * basePercent);

        // Project segments
        for (int n = 0; n < TrackConfig.DrawDistance; n++)
        {
            int segIndex = (baseIndex + n) % segments.Count;
            RoadSegment seg = segments[segIndex];

            float loopOffset = (segIndex < baseIndex) ? track.TrackLength : 0f;
            float segZNear = seg.WorldZ + loopOffset;
            float segZFar = segZNear + TrackConfig.SegmentLength;

            float camZ = player.Z;
            float nearZ = segZNear - camZ;
            float farZ = segZFar - camZ;

            float nearScale = camDepth / MathF.Max(1f, nearZ);
            float farScale = camDepth / MathF.Max(1f, farZ);

            float nearScreenY = horizon - (seg.ElevationY - playerY) * nearScale;
            float farScreenY = horizon - (segments[(segIndex + 1) % segments.Count].ElevationY - playerY) * farScale;

            // curve accumulation
            float curve = seg.Curve;
            float nearX = halfW + (x - player.X) * TrackConfig.RoadWidth * nearScale;
            dx += curve;
            x += dx;
            float farX = halfW + (x - player.X) * TrackConfig.RoadWidth * farScale;

            float nearW = TrackConfig.RoadWidth * nearScale;
            float farW = TrackConfig.RoadWidth * farScale;

            seg.NearProjection = new ProjectedPoint(nearX, nearScreenY, nearW, nearScale, nearZ <= camDepth);
            seg.FarProjection = new ProjectedPoint(farX, farScreenY, farW, farScale, farZ <= camDepth);
            seg.MaxDrawnY = maxY;

            // Skip behind camera or clipped by previous
            if (nearZ <= camDepth || farScreenY >= maxY)
                continue;

            // grass (left and right strips only, so sky/horizon remains visible)
            DrawQuad(
                0, nearScreenY,
                nearX - nearW * 1.25f, nearScreenY,
                farX - farW * 1.25f, farScreenY,
                0, farScreenY,
                seg.GrassColor);
            DrawQuad(
                nearX + nearW * 1.25f, nearScreenY,
                screenW, nearScreenY,
                screenW, farScreenY,
                farX + farW * 1.25f, farScreenY,
                seg.GrassColor);

            // rumble
            DrawQuad(
                nearX - nearW * 1.25f, nearScreenY,
                nearX + nearW * 1.25f, nearScreenY,
                farX + farW * 1.25f, farScreenY,
                farX - farW * 1.25f, farScreenY,
                seg.RumbleColor);

            // road
            DrawQuad(
                nearX - nearW, nearScreenY,
                nearX + nearW, nearScreenY,
                farX + farW, farScreenY,
                farX - farW, farScreenY,
                seg.RoadColor);

            // lane markers
            if (seg.LaneMarkerColor.A > 0)
            {
                float markerWNear = nearW * 0.025f;
                float markerWFar = farW * 0.025f;
                float laneNear = nearW * 0.3333f;
                float laneFar = farW * 0.3333f;

                // center dashed effect by skipping some bands using alpha already; draw two lane separators
                DrawQuad(nearX - laneNear - markerWNear, nearScreenY, nearX - laneNear + markerWNear, nearScreenY,
                         farX - laneFar + markerWFar, farScreenY, farX - laneFar - markerWFar, farScreenY, seg.LaneMarkerColor);
                DrawQuad(nearX + laneNear - markerWNear, nearScreenY, nearX + laneNear + markerWNear, nearScreenY,
                         farX + laneFar + markerWFar, farScreenY, farX + laneFar - markerWFar, farScreenY, seg.LaneMarkerColor);
            }

            maxY = farScreenY;
            seg.MaxDrawnY = maxY;
        }

        result.MaxY = maxY;
        result.CurveAccumulator = x;
        return result;
    }

    private static void DrawQuad(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, Color color)
    {
        // Raylib DrawTriangle uses counter-clockwise in screen coords? We'll draw two triangles covering the quad.
        var p1 = new Vector2(x1, y1);
        var p2 = new Vector2(x2, y2);
        var p3 = new Vector2(x3, y3);
        var p4 = new Vector2(x4, y4);
        Raylib.DrawTriangle(p1, p2, p3, color);
        Raylib.DrawTriangle(p1, p3, p4, color);
    }
}
