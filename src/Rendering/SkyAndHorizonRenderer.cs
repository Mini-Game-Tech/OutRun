using OutRun.Config;
using OutRun.Procedural;
using Raylib_cs;
using System.Numerics;

namespace OutRun.Rendering;

public sealed class SkyAndHorizonRenderer
{
    private readonly AssetRegistry _assets;

    public SkyAndHorizonRenderer(AssetRegistry assets)
    {
        _assets = assets;
    }

    public void Draw(float playerX, float curveAccumulator)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        int horizonY = (int)(h * 0.52f);

        // Sky
        Raylib.DrawTexturePro(
            _assets.Sky,
            new Rectangle(0, 0, _assets.Sky.Width, _assets.Sky.Height),
            new Rectangle(0, 0, w, horizonY + 40),
            Vector2.Zero,
            0f,
            Color.White);

        // Sun parallax
        float sunX = w * 0.5f - _assets.Sun.Width * 0.5f - curveAccumulator * 0.08f - playerX * 120f;
        float sunY = horizonY - 210;
        Raylib.DrawTexture(_assets.Sun, (int)sunX, (int)sunY, Color.White);

        // Mountains layers (parallax)
        float farOffset = -curveAccumulator * 0.15f - playerX * 80f;
        float nearOffset = -curveAccumulator * 0.32f - playerX * 160f;
        DrawTiledTexture(_assets.MountainFar, farOffset, horizonY - 170, 1.0f, new Color(255, 255, 255, 220));
        DrawTiledTexture(_assets.MountainNear, nearOffset, horizonY - 130, 1.05f, new Color(255, 255, 255, 255));

        // Horizon glow
        Raylib.DrawRectangleGradientV(horizonY - 10, 0, w, 90, new Color(255, 50, 150, 70), new Color(0, 0, 0, 0));

        // Ground/grid below horizon
        Raylib.DrawRectangle(0, horizonY, w, h - horizonY, new Color(14, 6, 28, 255));
        DrawPerspectiveGrid(horizonY, curveAccumulator, playerX);
    }

    private static void DrawTiledTexture(Texture2D tex, float offsetX, float y, float scale, Color tint)
    {
        float drawW = tex.Width * scale;
        float drawH = tex.Height * scale;
        float startX = offsetX % drawW;
        if (startX > 0) startX -= drawW;
        for (float x = startX; x < DisplayConfig.ScreenWidth + drawW; x += drawW)
        {
            Raylib.DrawTexturePro(
                tex,
                new Rectangle(0, 0, tex.Width, tex.Height),
                new Rectangle(x, y, drawW, drawH),
                Vector2.Zero,
                0f,
                tint);
        }
    }

    private void DrawPerspectiveGrid(int horizonY, float curveAccumulator, float playerX)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        int bottom = h;

        // Vertical-ish lines converging to center
        float centerX = w * 0.5f - curveAccumulator * 0.2f - playerX * 180f;
        for (int i = -12; i <= 12; i++)
        {
            float xBottom = centerX + i * 140f;
            float xTop = centerX + i * 18f;
            byte alpha = (byte)(40 + (12 - Math.Abs(i)) * 6);
            Color c = new Color((byte)255, (byte)0, (byte)170, alpha);
            Raylib.DrawLine((int)xTop, horizonY, (int)xBottom, bottom, c);
        }

        // Horizontal lines with perspective spacing
        for (int i = 1; i < 22; i++)
        {
            float p = i / 22f;
            float persp = p * p;
            int y = (int)(horizonY + (bottom - horizonY) * persp);
            byte a = (byte)(25 + p * 120);
            Raylib.DrawLine(0, y, w, y, new Color((byte)255, (byte)0, (byte)170, a));
        }
    }
}
