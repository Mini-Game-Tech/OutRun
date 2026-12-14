using OutRun.Config;
using OutRun.Procedural;
using OutRun.Simulation;
using Raylib_cs;
using System.Numerics;

namespace OutRun.Rendering;

public sealed class EntityRenderer
{
    private readonly AssetRegistry _assets;

    public EntityRenderer(AssetRegistry assets)
    {
        _assets = assets;
    }

    public void Render(WorldSimulation world, int cameraSegmentIndex)
    {
        IReadOnlyList<RoadSegment> segments = world.Track.Segments;
        if (segments.Count == 0) return;

        // Collect visible traffic with depth for painter's algorithm
        var visibleList = new List<(float depth, TrafficCar car, float scale, float x, float y)>(32);

        float trackLen = world.Track.TrackLength;
        foreach (TrafficCar car in world.Traffic)
        {
            float dz = car.WorldZ - world.Player.Z;
            if (dz < -trackLen * 0.5f) dz += trackLen;
            if (dz > trackLen * 0.5f) dz -= trackLen;
            if (dz <= 0 || dz > TrackConfig.DrawDistance * TrackConfig.SegmentLength) continue;

            int segIndex = (int)MathF.Floor(car.WorldZ / TrackConfig.SegmentLength) % segments.Count;
            if (segIndex < 0) segIndex += segments.Count;
            RoadSegment seg = segments[segIndex];
            ProjectedPoint p = seg.NearProjection;
            if (p.Scale <= 0.00001f) continue;
            if (p.ScreenY >= seg.MaxDrawnY) continue; // behind hill/occluded

            float scale = p.Scale;
            float x = p.ScreenX + car.LaneX * p.ScreenW;
            float y = p.ScreenY;
            visibleList.Add((dz, car, scale, x, y));
        }

        visibleList.Sort((a, b) => b.depth.CompareTo(a.depth));

        // Draw scenery and traffic from far to near
        for (int n = TrackConfig.DrawDistance - 1; n >= 0; n--)
        {
            int segIndex = (cameraSegmentIndex + n) % segments.Count;
            RoadSegment seg = segments[segIndex];

            // Scenery
            if (seg.Scenery.HasValue)
                DrawScenery(seg);

            // Traffic in this segment
            for (int i = 0; i < visibleList.Count; i++)
            {
                var item = visibleList[i];
                // draw when its segment matches (approx by depth bucket)
                int carSeg = (int)MathF.Floor(item.car.WorldZ / TrackConfig.SegmentLength) % segments.Count;
                if (carSeg < 0) carSeg += segments.Count;
                if (carSeg == segIndex)
                {
                    DrawTraffic(item.car, item.x, item.y, item.scale);
                }
            }
        }

        // Player car (always last/on top)
        DrawPlayer(world.Player);
    }

    private void DrawScenery(RoadSegment seg)
    {
        ProjectedPoint p = seg.NearProjection;
        if (p.Scale <= 0.00001f) return;
        if (p.ScreenY >= seg.MaxDrawnY + 2) return;

        float scale = p.Scale * seg.SceneryScale;
        float x = p.ScreenX + seg.SceneryOffsetX * p.ScreenW;
        float y = p.ScreenY;

        switch (seg.Scenery)
        {
            case SceneryKind.PalmTreeLeft:
            case SceneryKind.PalmTreeRight:
                DrawSprite(_assets.PalmTree, x, y, scale, 420f, 620f, -0.5f, 1.0f);
                break;
            case SceneryKind.SynthSignLeft:
                DrawSprite(_assets.BillboardCoast, x, y, scale, 520f, 320f, -0.5f, 1.0f);
                break;
            case SceneryKind.SynthSignRight:
                DrawSprite(_assets.BillboardSunset, x, y, scale, 520f, 320f, -0.5f, 1.0f);
                break;
            case SceneryKind.NeonArch:
                DrawNeonArch(x, y, p.ScreenW, scale);
                break;
        }
    }

    private void DrawTraffic(TrafficCar car, float x, float y, float scale)
    {
        Texture2D tex = _assets.GetTrafficTexture(car.Variant);
        // Darken slightly based on distance
        float fog = Math.Clamp(scale * 3.5f, 0.35f, 1f);
        Color tint = new Color((byte)(255 * fog), (byte)(255 * fog), (byte)(255 * fog), (byte)255);
        DrawSprite(tex, x, y, scale, 260f, 140f, -0.5f, 1.0f, tint);
    }

    private void DrawPlayer(PlayerCar player)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        float baseX = w * 0.5f;
        float baseY = h * 0.86f;

        // bounce based on speed
        float bounce = MathF.Sin((float)Raylib.GetTime() * (6f + player.SpeedRatio * 18f)) * (1.5f + player.SpeedRatio * 4f);
        float tilt = player.SteerAngle * 10f;
        float x = baseX + player.SteerAngle * w * 0.06f;
        float y = baseY + bounce;

        // shadow
        Raylib.DrawEllipse((int)x, (int)(y + 28), 120, 22, new Color(0, 0, 0, 90));

        Texture2D tex = _assets.PlayerCar;
        float destW = 360f;
        float destH = 180f;
        Rectangle src = new(0, 0, tex.Width, tex.Height);
        Rectangle dest = new(x, y, destW, destH);
        Vector2 origin = new(destW * 0.5f, destH * 0.85f);

        // slight squash when off road/skid could be indicated by tint
        Color tint = player.IsOffRoad ? new Color(255, 220, 220, 255) : Color.White;
        Raylib.DrawTexturePro(tex, src, dest, origin, tilt, tint);

        // speed wind lines
        if (player.SpeedRatio > 0.55f)
        {
            byte a = (byte)(Math.Min(1f, (player.SpeedRatio - 0.55f) / 0.45f) * 120);
            for (int i = 0; i < 3; i++)
            {
                int lx = (int)(x - 220 - i * 30);
                int ly = (int)(y - 40 + i * 18);
                Raylib.DrawRectangle(lx, ly, 60 - i * 10, 3, new Color((byte)255, (byte)255, (byte)255, a));
                Raylib.DrawRectangle((int)(x + 160 + i * 30), ly, 60 - i * 10, 3, new Color((byte)255, (byte)255, (byte)255, a));
            }
        }
    }

    private static void DrawSprite(Texture2D tex, float x, float y, float scale, float baseWidth, float baseHeight, float originXRatio, float originYRatio, Color? tint = null)
    {
        float w = baseWidth * scale * (DisplayConfig.ScreenWidth / 1280f);
        float h = baseHeight * scale * (DisplayConfig.ScreenWidth / 1280f);
        if (w < 2 || h < 2) return;
        if (w > 2000 || h > 2000) return;

        Rectangle src = new(0, 0, tex.Width, tex.Height);
        Rectangle dest = new(x, y, w, h);
        Vector2 origin = new(w * -originXRatio, h * originYRatio);
        Raylib.DrawTexturePro(tex, src, dest, origin, 0f, tint ?? Color.White);
    }

    private static void DrawNeonArch(float x, float y, float roadWidth, float scale)
    {
        float w = roadWidth * 2.6f;
        float h = 420f * scale * (DisplayConfig.ScreenWidth / 1280f);
        float thickness = MathF.Max(4f, 10f * scale);
        if (h < 10) return;

        Color pink = new Color(255, 0, 170, 220);
        Color cyan = new Color(0, 245, 255, 200);
        // pillars
        Raylib.DrawRectangle((int)(x - w * 0.5f), (int)(y - h), (int)thickness, (int)h, pink);
        Raylib.DrawRectangle((int)(x + w * 0.5f - thickness), (int)(y - h), (int)thickness, (int)h, pink);
        // top bar
        Raylib.DrawRectangle((int)(x - w * 0.5f), (int)(y - h), (int)w, (int)thickness, cyan);
        // inner glow bars
        Raylib.DrawRectangle((int)(x - w * 0.35f), (int)(y - h + thickness * 2), (int)(w * 0.7f), (int)MathF.Max(2f, thickness * 0.4f), new Color(255, 255, 255, 120));
    }
}
