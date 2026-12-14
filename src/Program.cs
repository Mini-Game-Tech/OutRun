using OutRun.Config;
using OutRun.Core;
using Raylib_cs;

namespace OutRun;

internal static class Program
{
    [STAThread]
    public static void Main()
    {
        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
        Raylib.InitWindow(DisplayConfig.ScreenWidth, DisplayConfig.ScreenHeight, DisplayConfig.WindowTitle);
        Raylib.SetExitKey(KeyboardKey.Null); // Evita che ESC chiuda subito la finestra senza passare dai menu
        Raylib.SetTargetFPS(DisplayConfig.TargetFps);

        Raylib.InitAudioDevice();

        using (var game = new GameLoop())
        {
            game.Run();
        }

        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();
    }
}