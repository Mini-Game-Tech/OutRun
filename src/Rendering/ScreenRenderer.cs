using OutRun.Config;
using OutRun.Core;
using OutRun.Procedural;
using OutRun.Simulation;
using Raylib_cs;
using System.Numerics;

namespace OutRun.Rendering;

public sealed class ScreenRenderer
{
    private readonly AssetRegistry _assets;
    private readonly SkyAndHorizonRenderer _sky;
    private readonly RoadRenderer _road;
    private readonly EntityRenderer _entities;
    private readonly HudRenderer _hud;

    public ScreenRenderer(AssetRegistry assets)
    {
        _assets = assets;
        _sky = new SkyAndHorizonRenderer(assets);
        _road = new RoadRenderer();
        _entities = new EntityRenderer(assets);
        _hud = new HudRenderer();
    }

    public void Render(GameState state, WorldSimulation world, RaceSession session, GameSettings settings,
        int mainMenuIndex, int optionsIndex, float countdownTimer)
    {
        Raylib.ClearBackground(new Color(8, 4, 18, 255));

        switch (state)
        {
            case GameState.MainMenu:
                DrawWorld(world);
                DrawMainMenu(mainMenuIndex);
                break;

            case GameState.HowToPlay:
                DrawWorld(world);
                DrawHowToPlay();
                break;

            case GameState.Options:
                DrawWorld(world);
                DrawOptions(settings, optionsIndex);
                break;

            case GameState.Countdown:
                DrawWorld(world);
                _hud.DrawRaceHud(session, world.Player, settings);
                _hud.DrawCountdown(countdownTimer);
                break;

            case GameState.Racing:
                DrawWorld(world);
                _hud.DrawRaceHud(session, world.Player, settings);
                break;

            case GameState.Paused:
                DrawWorld(world);
                _hud.DrawRaceHud(session, world.Player, settings);
                _hud.DrawPaused();
                break;

            case GameState.GameOver:
                DrawWorld(world);
                _hud.DrawGameOver(session);
                break;
        }

        if (settings.CrtEffectEnabled)
            DrawCrtOverlay();
    }

    private void DrawWorld(WorldSimulation world)
    {
        // Sky/horizon background
        _sky.Draw(world.Player.X, GetApproxCurve(world));

        // Road (paints over horizon ground area) then entities
        RoadRenderResult result = _road.Render(world.Track, world.Player);
        _entities.Render(world, result.CameraSegmentIndex);
    }

    private static float GetApproxCurve(WorldSimulation world)
    {
        // Approximate curve offset for sky parallax using player lateral position and segment curve
        var seg = world.Track.Segments.Count > 0 ? world.Track.GetSegmentAtZ(world.Player.Z) : null;
        float curve = seg?.Curve ?? 0f;
        return curve * world.Player.Z * 0.001f;
    }

    private void DrawMainMenu(int selectedIndex)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;

        DrawDimPanel(0, 0, w, h, 0.25f);

        // Logo
        float logoW = 760;
        float logoH = 186;
        Rectangle src = new(0, 0, _assets.Logo.Width, _assets.Logo.Height);
        Rectangle dest = new(w * 0.5f, 150, logoW, logoH);
        Vector2 origin = new(logoW * 0.5f, logoH * 0.5f);
        // glow shadow
        Raylib.DrawTexturePro(_assets.Logo, src, new Rectangle(dest.X + 4, dest.Y + 4, logoW, logoH), origin, 0f, new Color(255, 0, 150, 120));
        Raylib.DrawTexturePro(_assets.Logo, src, dest, origin, 0f, Color.White);

        string subtitle = "ARCADE DRIVING EXPERIENCE";
        int subW = Raylib.MeasureText(subtitle, 24);
        Raylib.DrawText(subtitle, w / 2 - subW / 2, 250, 24, new Color(0, 245, 255, 220));

        string[] options = ["GIOCA", "COME SI GIOCA", "OPZIONI", "ESCI"];
        int baseY = 360;
        for (int i = 0; i < options.Length; i++)
        {
            bool selected = i == selectedIndex;
            string label = options[i];
            int fontSize = selected ? 44 : 34;
            int tw = Raylib.MeasureText(label, fontSize);
            int x = w / 2 - tw / 2;
            int y = baseY + i * 68;

            if (selected)
            {
                float pulse = 0.6f + 0.4f * MathF.Sin((float)Raylib.GetTime() * 6f);
                Color glow = new Color((byte)255, (byte)60, (byte)180, (byte)(120 * pulse));
                Raylib.DrawRectangle(x - 30, y - 8, tw + 60, fontSize + 16, glow);
                Raylib.DrawText(">", x - 40, y, fontSize, new Color(255, 230, 90, 255));
                Raylib.DrawText("<", x + tw + 16, y, fontSize, new Color(255, 230, 90, 255));
                Raylib.DrawText(label, x, y, fontSize, new Color(255, 240, 120, 255));
            }
            else
            {
                Raylib.DrawText(label, x, y, fontSize, new Color(220, 220, 235, 200));
            }
        }

        DrawCenteredText("Frecce/WASD: naviga   ENTER/SPAZIO: conferma   ESC: indietro", h - 60, 20, new Color(180, 180, 200, 180));
        DrawCenteredText("Raylib-cs  |  Synthwave Edition", h - 32, 18, new Color(255, 0, 170, 150));
    }

    private void DrawHowToPlay()
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        DrawDimPanel(120, 80, w - 240, h - 160, 0.72f);

        DrawCenteredText("COME SI GIOCA", 120, 52, new Color(0, 245, 255, 255));

        string[] lines =
        [
            "OBIETTIVO",
            "Guida il più lontano possibile prima che scada il tempo.",
            "Raggiungi i checkpoint per ottenere secondi bonus e punti.",
            "",
            "CONTROLLI",
            "FRECCE / WASD  -  Sterza, accelera e frena",
            "SPAZIO         -  Frena (alternativa)",
            "P / ESC        -  Pausa durante la gara",
            "M              -  Torna al menu dalla pausa",
            "",
            "CONSIGLI",
            "Evita il traffico e resta in strada: fuori pista perdi velocità.",
            "Le curve forti richiedono di anticipare lo sterzo.",
        ];

        int y = 200;
        foreach (string line in lines)
        {
            bool heading = line is "OBIETTIVO" or "CONTROLLI" or "CONSIGLI";
            bool empty = string.IsNullOrEmpty(line);
            if (empty) { y += 10; continue; }
            if (heading)
            {
                Raylib.DrawText(line, 200, y, 28, new Color(255, 220, 90, 255));
                y += 40;
            }
            else
            {
                Raylib.DrawText(line, 220, y, 24, new Color(230, 230, 240, 230));
                y += 34;
            }
        }

        DrawCenteredText("ENTER / ESC per tornare al menu", h - 110, 24, new Color(255, 120, 200, 230));
    }

    private void DrawOptions(GameSettings settings, int selectedIndex)
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        DrawDimPanel(180, 90, w - 360, h - 180, 0.75f);

        DrawCenteredText("OPZIONI", 130, 52, new Color(0, 245, 255, 255));

        string volume = $"{(int)MathF.Round(settings.MasterVolume * 100)}%";
        string music = settings.MusicEnabled ? "ON" : "OFF";
        string difficulty = settings.Difficulty switch
        {
            DifficultyLevel.Facile => "FACILE",
            DifficultyLevel.ArcadeHard => "ARCADE HARD",
            _ => "NORMALE"
        };
        string crt = settings.CrtEffectEnabled ? "ON" : "OFF";

        (string label, string value)[] rows =
        [
            ("VOLUME MASTER", volume),
            ("MUSICA", music),
            ("DIFFICOLTA'", difficulty),
            ("EFFETTO CRT", crt),
            ("INDIETRO", "")
        ];

        int baseY = 260;
        for (int i = 0; i < rows.Length; i++)
        {
            bool selected = i == selectedIndex;
            Color labelColor = selected ? new Color(255, 240, 120, 255) : new Color(220, 220, 235, 210);
            Color valueColor = selected ? new Color(0, 245, 255, 255) : new Color(180, 255, 255, 200);
            int fontSize = selected ? 34 : 30;
            int y = baseY + i * 72;

            if (selected)
            {
                Raylib.DrawRectangle(240, y - 10, w - 480, 52, new Color(255, 0, 150, 50));
                Raylib.DrawRectangleLines(240, y - 10, w - 480, 52, new Color(255, 0, 150, 120));
            }

            Raylib.DrawText(rows[i].label, 300, y, fontSize, labelColor);

            if (!string.IsNullOrEmpty(rows[i].value))
            {
                string v = $"<  {rows[i].value}  >";
                int vw = Raylib.MeasureText(v, fontSize);
                Raylib.DrawText(v, w - 320 - vw / 2, y, fontSize, valueColor);
            }
        }

        DrawCenteredText("SINISTRA/DESTRA: modifica   ENTER: conferma   ESC: indietro", h - 120, 22, new Color(190, 190, 210, 190));
    }

    private static void DrawDimPanel(int x, int y, int w, int h, float alpha)
    {
        Raylib.DrawRectangle(x, y, w, h, new Color(0, 0, 0, (int)(alpha * 255)));
        Raylib.DrawRectangleLines(x, y, w, h, new Color(255, 0, 170, 120));
        Raylib.DrawRectangleLines(x + 2, y + 2, w - 4, h - 4, new Color(0, 245, 255, 70));
    }

    private static void DrawCenteredText(string text, int y, int fontSize, Color color)
    {
        int tw = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, DisplayConfig.ScreenWidth / 2 - tw / 2, y, fontSize, color);
    }

    private static void DrawCrtOverlay()
    {
        int w = DisplayConfig.ScreenWidth;
        int h = DisplayConfig.ScreenHeight;
        // scanlines
        for (int y = 0; y < h; y += 3)
        {
            Raylib.DrawRectangle(0, y, w, 1, new Color(0, 0, 0, 35));
        }
        // vignette
        Raylib.DrawRectangleGradientV(0, 0, w, 90, new Color(0, 0, 0, 90), new Color(0, 0, 0, 0));
        Raylib.DrawRectangleGradientV(0, h - 120, w, 120, new Color(0, 0, 0, 0), new Color(0, 0, 0, 120));
        Raylib.DrawRectangleGradientH(0, 0, 120, h, new Color(0, 0, 0, 70), new Color(0, 0, 0, 0));
        Raylib.DrawRectangleGradientH(w - 120, 0, 120, h, new Color(0, 0, 0, 0), new Color(0, 0, 0, 70));
    }
}
