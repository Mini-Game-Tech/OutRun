using OutRun.Simulation;
using Raylib_cs;
using System.Numerics;

namespace OutRun.Procedural;

public static class TextureFactory
{
    public static Texture2D CreatePlayerCarTexture()
    {
        const int w = 256;
        const int h = 128;
        Image img = Raylib.GenImageColor(w, h, Color.Blank);

        // Shadow
        Raylib.ImageDrawRectangle(ref img, 28, 86, 200, 28, new Color(0, 0, 0, 90));

        // Main body
        DrawRoundedRect(ref img, 36, 44, 184, 44, 8, new Color(210, 20, 40, 255));
        DrawRoundedRect(ref img, 28, 62, 200, 28, 8, new Color(165, 10, 30, 255));

        // Upper cabin
        DrawRoundedRect(ref img, 86, 20, 84, 36, 8, new Color(28, 28, 40, 255));
        Raylib.ImageDrawRectangle(ref img, 92, 26, 72, 20, new Color(120, 220, 255, 200));

        // Tail lights
        Raylib.ImageDrawRectangle(ref img, 40, 66, 18, 10, new Color(255, 70, 70, 255));
        Raylib.ImageDrawRectangle(ref img, 198, 66, 18, 10, new Color(255, 70, 70, 255));
        // Headlights
        Raylib.ImageDrawRectangle(ref img, 40, 84, 16, 6, new Color(255, 245, 180, 255));
        Raylib.ImageDrawRectangle(ref img, 200, 84, 16, 6, new Color(255, 245, 180, 255));

        // Stripe
        Raylib.ImageDrawRectangle(ref img, 60, 52, 136, 4, new Color(255, 225, 80, 255));

        // Wheels
        Raylib.ImageDrawRectangle(ref img, 44, 88, 34, 20, new Color(18, 18, 20, 255));
        Raylib.ImageDrawRectangle(ref img, 178, 88, 34, 20, new Color(18, 18, 20, 255));
        Raylib.ImageDrawRectangle(ref img, 50, 92, 22, 12, new Color(90, 90, 95, 255));
        Raylib.ImageDrawRectangle(ref img, 184, 92, 22, 12, new Color(90, 90, 95, 255));

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateTrafficCarTexture(TrafficVariant variant)
    {
        const int w = 256;
        const int h = 128;
        Image img = Raylib.GenImageColor(w, h, Color.Blank);

        Color body = variant switch
        {
            TrafficVariant.CyanSport => new Color(0, 190, 230, 255),
            TrafficVariant.AmberCoupe => new Color(240, 150, 30, 255),
            _ => new Color(170, 70, 235, 255)
        };
        Color dark = new Color((byte)(body.R * 0.6f), (byte)(body.G * 0.6f), (byte)(body.B * 0.6f), (byte)255);

        Raylib.ImageDrawRectangle(ref img, 28, 86, 200, 28, new Color(0, 0, 0, 90));
        DrawRoundedRect(ref img, 38, 46, 180, 42, 8, body);
        DrawRoundedRect(ref img, 30, 64, 196, 24, 7, dark);
        DrawRoundedRect(ref img, 88, 22, 80, 34, 8, new Color(25, 25, 35, 255));
        Raylib.ImageDrawRectangle(ref img, 94, 28, 68, 18, new Color(150, 230, 255, 190));

        // lights
        Raylib.ImageDrawRectangle(ref img, 42, 66, 18, 10, new Color(255, 80, 80, 255));
        Raylib.ImageDrawRectangle(ref img, 196, 66, 18, 10, new Color(255, 80, 80, 255));
        Raylib.ImageDrawRectangle(ref img, 42, 84, 14, 5, new Color(255, 250, 190, 255));
        Raylib.ImageDrawRectangle(ref img, 200, 84, 14, 5, new Color(255, 250, 190, 255));

        // wheels
        Raylib.ImageDrawRectangle(ref img, 48, 88, 32, 20, new Color(16, 16, 18, 255));
        Raylib.ImageDrawRectangle(ref img, 176, 88, 32, 20, new Color(16, 16, 18, 255));

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreatePalmTreeTexture()
    {
        const int w = 256;
        const int h = 384;
        Image img = Raylib.GenImageColor(w, h, Color.Blank);

        // trunk
        for (int i = 0; i < 18; i++)
        {
            int y = 120 + i * 14;
            int sway = (int)(MathF.Sin(i * 0.35f) * 6);
            Color trunk = i % 2 == 0 ? new Color(74, 40, 24, 255) : new Color(96, 56, 34, 255);
            Raylib.ImageDrawRectangle(ref img, 118 + sway, y, 20, 16, trunk);
        }

        // leaves
        Color leaf = new Color(35, 210, 120, 255);
        Color leafDark = new Color(18, 140, 80, 255);
        Vector2 center = new(128, 120);
        for (int i = 0; i < 7; i++)
        {
            float angle = -140f + i * 40f;
            DrawLeaf(ref img, center, angle, 110f, 26f, i % 2 == 0 ? leaf : leafDark);
        }

        // neon rim
        for (int i = 0; i < 7; i++)
        {
            float angle = -140f + i * 40f;
            DrawLeafOutline(ref img, center, angle, 110f, 26f, new Color(255, 60, 200, 180));
        }

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateBillboardTexture(string title, string subtitle, Color accent)
    {
        const int w = 512;
        const int h = 256;
        Image img = Raylib.GenImageColor(w, h, Color.Blank);

        // pole
        Raylib.ImageDrawRectangle(ref img, 246, 140, 20, 116, new Color(60, 60, 70, 255));
        Raylib.ImageDrawRectangle(ref img, 242, 140, 28, 10, accent);

        // board
        Raylib.ImageDrawRectangle(ref img, 56, 30, 400, 130, new Color(10, 10, 20, 245));
        Raylib.ImageDrawRectangleLines(ref img, new Rectangle(56, 30, 400, 130), 4, accent);
        Raylib.ImageDrawRectangleLines(ref img, new Rectangle(64, 38, 384, 114), 2, new Color(255, 255, 255, 120));

        // glow stripes
        for (int i = 0; i < 6; i++)
        {
            int y = 136 - i * 8;
            byte a = (byte)(40 + i * 18);
            Raylib.ImageDrawRectangle(ref img, 66, y, 380, 2, new Color(accent.R, accent.G, accent.B, a));
        }

        Raylib.ImageDrawText(ref img, title, 92, 62, 54, Color.White);
        Raylib.ImageDrawText(ref img, subtitle, 120, 118, 24, accent);

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateLogoTexture()
    {
        const int w = 900;
        const int h = 220;
        Image img = Raylib.GenImageColor(w, h, Color.Blank);

        // fake chrome gradient by stripes
        for (int y = 0; y < h; y++)
        {
            float p = y / (float)h;
            byte v = (byte)(80 + 140 * (1f - MathF.Abs(p - 0.45f) * 1.4f));
            Raylib.ImageDrawLine(ref img, 0, y, w, y, new Color(v, v, (byte)Math.Min(255, v + 30), (byte)0));
        }

        Raylib.ImageDrawText(ref img, "OUTRUN", 72, 44, 128, new Color(255, 40, 140, 255));
        Raylib.ImageDrawText(ref img, "OUTRUN", 66, 38, 128, new Color(255, 220, 90, 255));
        Raylib.ImageDrawText(ref img, "SYNTHWAVE EDITION", 240, 160, 34, new Color(0, 240, 255, 255));

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateSkyTexture(int width, int height)
    {
        Image img = Raylib.GenImageColor(width, height, Color.Black);
        for (int y = 0; y < height; y++)
        {
            float p = y / (float)height;
            Color c = LerpColor(new Color(6, 2, 20, 255), new Color(58, 8, 90, 255), p * 0.65f);
            c = LerpColor(c, new Color(255, 70, 20, 255), MathF.Max(0f, (p - 0.55f) * 1.8f));
            Raylib.ImageDrawLine(ref img, 0, y, width, y, c);
        }

        // Stars
        Random rng = new(42);
        for (int i = 0; i < 220; i++)
        {
            int x = rng.Next(0, width);
            int y = rng.Next(0, (int)(height * 0.55f));
            byte b = (byte)rng.Next(140, 255);
            Raylib.ImageDrawPixel(ref img, x, y, new Color(b, b, (byte)255, (byte)rng.Next(120, 255)));
        }

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateSunTexture(int size)
    {
        Image img = Raylib.GenImageColor(size, size, Color.Blank);
        int cx = size / 2;
        int cy = size / 2;
        int r = size / 2 - 8;

        for (int y = -r; y <= r; y++)
        {
            for (int x = -r; x <= r; x++)
            {
                float d = MathF.Sqrt(x * x + y * y);
                if (d > r) continue;
                float p = d / r;
                Color c = LerpColor(new Color(255, 245, 140, 255), new Color(255, 50, 120, 255), p);
                // horizontal stripes in lower part
                float ny = (y + r) / (float)(r * 2);
                if (ny > 0.55f)
                {
                    int stripe = (int)((ny - 0.55f) * 40f);
                    if (stripe % 2 == 0 && ny < 0.95f)
                        c = new Color(c.R, c.G, c.B, (byte)40);
                }
                Raylib.ImageDrawPixel(ref img, cx + x, cy + y, c);
            }
        }

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateMountainTexture(int width, int height, Color color, int seed)
    {
        Image img = Raylib.GenImageColor(width, height, Color.Blank);
        Random rng = new(seed);
        int points = 14;
        int[] ys = new int[points];
        int baseY = (int)(height * 0.75f);
        for (int i = 0; i < points; i++)
        {
            float t = i / (float)(points - 1);
            float peak = MathF.Sin(t * MathF.PI) * height * 0.55f;
            float noise = (float)(rng.NextDouble() * 40 - 20);
            ys[i] = (int)(baseY - peak + noise);
        }

        for (int x = 0; x < width; x++)
        {
            float t = x / (float)(width - 1) * (points - 1);
            int i0 = (int)MathF.Floor(t);
            int i1 = Math.Min(points - 1, i0 + 1);
            float f = t - i0;
            int yTop = (int)(ys[i0] + (ys[i1] - ys[i0]) * f);
            Raylib.ImageDrawLine(ref img, x, yTop, x, height - 1, color);
        }

        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    public static Texture2D CreateGridTexture(int size)
    {
        Image img = Raylib.GenImageColor(size, size, new Color(10, 5, 25, 255));
        Color line = new Color(255, 0, 170, 90);
        for (int i = 0; i <= size; i += 32)
        {
            Raylib.ImageDrawLine(ref img, i, 0, i, size, line);
            Raylib.ImageDrawLine(ref img, 0, i, size, i, line);
        }
        Texture2D tex = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
        Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
        return tex;
    }

    private static void DrawRoundedRect(ref Image img, int x, int y, int w, int h, int radius, Color color)
    {
        Raylib.ImageDrawRectangle(ref img, x + radius, y, w - radius * 2, h, color);
        Raylib.ImageDrawRectangle(ref img, x, y + radius, w, h - radius * 2, color);
        Raylib.ImageDrawCircle(ref img, x + radius, y + radius, radius, color);
        Raylib.ImageDrawCircle(ref img, x + w - radius - 1, y + radius, radius, color);
        Raylib.ImageDrawCircle(ref img, x + radius, y + h - radius - 1, radius, color);
        Raylib.ImageDrawCircle(ref img, x + w - radius - 1, y + h - radius - 1, radius, color);
    }

    private static void DrawLeaf(ref Image img, Vector2 center, float angleDeg, float length, float width, Color color)
    {
        float a = angleDeg * MathF.PI / 180f;
        Vector2 tip = new(center.X + MathF.Cos(a) * length, center.Y + MathF.Sin(a) * length);
        Vector2 left = new(center.X + MathF.Cos(a - 0.35f) * width, center.Y + MathF.Sin(a - 0.35f) * width);
        Vector2 right = new(center.X + MathF.Cos(a + 0.35f) * width, center.Y + MathF.Sin(a + 0.35f) * width);
        Raylib.ImageDrawTriangle(ref img, center, left, tip, color);
        Raylib.ImageDrawTriangle(ref img, center, tip, right, color);
    }

    private static void DrawLeafOutline(ref Image img, Vector2 center, float angleDeg, float length, float width, Color color)
    {
        float a = angleDeg * MathF.PI / 180f;
        Vector2 tip = new(center.X + MathF.Cos(a) * length, center.Y + MathF.Sin(a) * length);
        Raylib.ImageDrawLine(ref img, (int)center.X, (int)center.Y, (int)tip.X, (int)tip.Y, color);
    }

    private static Color LerpColor(Color a, Color b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return new Color(
            (byte)(a.R + (b.R - a.R) * t),
            (byte)(a.G + (b.G - a.G) * t),
            (byte)(a.B + (b.B - a.B) * t),
            (byte)(a.A + (b.A - a.A) * t));
    }
}
