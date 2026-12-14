using OutRun.Config;
using OutRun.Core;
using OutRun.Simulation;
using Raylib_cs;

namespace OutRun.Rendering;

public sealed class HudRenderer
{
    public void DrawRaceHud(RaceSession session, PlayerCar player, GameSettings settings)
    {
        int w = DisplayConfig.ScreenWidth;
        // top bar
        Raylib.DrawRectangle(0, 0, w, 92, new Color(0, 0, 0, 110));
        Raylib.DrawRectangleGradientH(0, 88, w, 4, new Color(255, 0, 170, 220), new Color(0, 245, 255, 220));

        DrawLabelValue("SCORE", session.Score.ToString("D6"), 40, 16, new Color(255, 220, 90, 255));
        DrawLabelValue("TIME", FormatTime(session.TimeRemaining), w / 2 - 70, 16, session.TimeRemaining < 10f ? new Color(255, 70, 70, 255) : new Color(120, 255, 170, 255));
        DrawLabelValue("SPEED", $"{player.SpeedKmh} km/h", w - 280, 16, new Color(0, 240, 255, 255));

        // stage / difficulty
        string diff = settings.Difficulty switch
        {
            DifficultyLevel.Facile => "FACILE",
            DifficultyLevel.ArcadeHard => "ARCADE HARD",
            _ => "NORMALE"
        };
        Raylib.DrawText($"STAGE {session.CheckpointStage}  |  {diff}", 42, 66, 18, new Color(220, 220, 230, 200));

        // progress to next checkpoint
        float prevCheckpoint = MathF.Max(0, session.NextCheckpointDistance - 180000f);
        float segmentLen = 180000f;
        float p = Math.Clamp((session.DistanceTraveled - prevCheckpoint) / segmentLen, 0f, 1f);
        DrawProgressBar(w - 320, 66, 260, 14, p, new Color(255, 0, 170, 255), new Color(0, 245, 255, 255));

        // speed bar
        DrawProgressBar(w - 320, 44, 260, 10, player.SpeedRatio, new Color(255, 90, 0, 255), new Color(255, 230, 0, 255));

        // checkpoint banner
        if (session.CheckpointBannerTimer > 0f)
        {
            float t = session.CheckpointBannerTimer;
            byte a = (byte)(Math.Clamp(t / 0.3f, 0f, 1f) * 255);
            string msg = "CHECKPOINT!";
            int fontSize = 54;
            int tw = Raylib.MeasureText(msg, fontSize);
            Raylib.DrawText(msg, w / 2 - tw / 2 + 3, 150 + 3, fontSize, new Color((byte)0, (byte)0, (byte)0, a));
            Raylib.DrawText(msg, w / 2 - tw / 2, 150, fontSize, new Color((byte)255, (byte)240, (byte)90, a));
            string sub = "+TIME  +2500";
            int sw = Raylib.MeasureText(sub, 24);
            Raylib.DrawText(sub, w / 2 - sw / 2, 210, 24, new Color((byte)0, (byte)245, (byte)255, a));
        }

        // off-road warning
        if (player.IsOffRoad && player.SpeedRatio > 0.2f)
        {
            string warn = "OFF ROAD!";
            int tw = Raylib.MeasureText(warn, 28);
            Raylib.DrawText(warn, w / 2 - tw / 2, DisplayConfig.ScreenHeight - 140, 28, new Color(255, 80, 80, 220));
        }
    }

    public void DrawCountdown(float countdownTimer)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        int number = (int)MathF.Ceiling(countdownTimer);
        string text = number > 0 ? number.ToString() : "GO!";
        Color color = number > 0 ? new Color(255, 230, 80, 255) : new Color(90, 255, 140, 255);
        int fontSize = number > 0 ? 140 : 110;

        Raylib.DrawRectangle(0, 0, w, h, new Color(0, 0, 0, 60));
        int tw = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, w / 2 - tw / 2 + 4, h / 2 - fontSize / 2 + 4, fontSize, new Color(0, 0, 0, 180));
        Raylib.DrawText(text, w / 2 - tw / 2, h / 2 - fontSize / 2, fontSize, color);

        string sub = "PREPARATI...";
        int sw = Raylib.MeasureText(sub, 28);
        Raylib.DrawText(sub, w / 2 - sw / 2, h / 2 + 90, 28, new Color(255, 255, 255, 200));
    }

    public void DrawPaused()
    {
        DrawCenterOverlay("PAUSA", "P / ESC - Riprendi    M - Menu principale", new Color(0, 240, 255, 255));
    }

    public void DrawGameOver(RaceSession session)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        Raylib.DrawRectangle(0, 0, w, h, new Color(10, 0, 20, 170));

        string title = "GAME OVER";
        int ts = 96;
        int tw = Raylib.MeasureText(title, ts);
        Raylib.DrawText(title, w / 2 - tw / 2 + 4, 170 + 4, ts, new Color(0, 0, 0, 180));
        Raylib.DrawText(title, w / 2 - tw / 2, 170, ts, new Color(255, 60, 100, 255));

        string score = $"SCORE  {session.Score:D6}";
        string dist = $"DISTANZA  {session.DistanceTraveled / 1000f:0.0} km";
        string stage = $"STAGE RAGGIUNTO  {session.CheckpointStage}";
        DrawCenteredLine(score, 320, 36, new Color(255, 230, 90, 255));
        DrawCenteredLine(dist, 370, 28, Color.White);
        DrawCenteredLine(stage, 410, 28, new Color(0, 245, 255, 255));

        DrawCenteredLine("ENTER / SPAZIO - Riprova", 500, 26, new Color(200, 255, 200, 255));
        DrawCenteredLine("ESC - Torna al menu", 540, 24, new Color(200, 200, 210, 220));
    }

    private static void DrawLabelValue(string label, string value, int x, int y, Color valueColor)
    {
        Raylib.DrawText(label, x, y, 18, new Color(200, 200, 210, 200));
        Raylib.DrawText(value, x, y + 22, 34, valueColor);
    }

    private static void DrawProgressBar(int x, int y, int w, int h, float progress, Color c1, Color c2)
    {
        progress = Math.Clamp(progress, 0f, 1f);
        Raylib.DrawRectangle(x, y, w, h, new Color(40, 40, 55, 200));
        int fill = (int)(w * progress);
        if (fill > 0)
            Raylib.DrawRectangleGradientH(x, y, fill, h, c1, c2);
        Raylib.DrawRectangleLines(x, y, w, h, new Color(255, 255, 255, 80));
    }

    private static void DrawCenterOverlay(string title, string subtitle, Color titleColor)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        Raylib.DrawRectangle(0, 0, w, h, new Color(0, 0, 0, 130));
        int tw = Raylib.MeasureText(title, 84);
        Raylib.DrawText(title, w / 2 - tw / 2, h / 2 - 80, 84, titleColor);
        int sw = Raylib.MeasureText(subtitle, 26);
        Raylib.DrawText(subtitle, w / 2 - sw / 2, h / 2 + 30, 26, Color.White);
    }

    private static void DrawCenteredLine(string text, int y, int fontSize, Color color)
    {
        int tw = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, DisplayConfig.ScreenWidth / 2 - tw / 2, y, fontSize, color);
    }

    private static string FormatTime(float seconds)
    {
        seconds = MathF.Max(0f, seconds);
        int m = (int)(seconds / 60f);
        int s = (int)(seconds % 60f);
        int ms = (int)((seconds - MathF.Floor(seconds)) * 100f);
        return $"{m:00}:{s:00}.{ms:00}";
    }
}
