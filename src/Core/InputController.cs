using Raylib_cs;

namespace OutRun.Core;

public sealed class InputController
{
    public float Steer { get; private set; }
    public bool Accelerate { get; private set; }
    public bool Brake { get; private set; }
    public bool MenuUp { get; private set; }
    public bool MenuDown { get; private set; }
    public bool MenuLeft { get; private set; }
    public bool MenuRight { get; private set; }
    public bool Confirm { get; private set; }
    public bool BackOrPause { get; private set; }

    public void Update()
    {
        Steer = 0f;
        if (Raylib.IsKeyDown(KeyboardKey.Left) || Raylib.IsKeyDown(KeyboardKey.A)) Steer -= 1f;
        if (Raylib.IsKeyDown(KeyboardKey.Right) || Raylib.IsKeyDown(KeyboardKey.D)) Steer += 1f;

        Accelerate = Raylib.IsKeyDown(KeyboardKey.Up) || Raylib.IsKeyDown(KeyboardKey.W);
        Brake = Raylib.IsKeyDown(KeyboardKey.Down) || Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Space);

        MenuUp = Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W);
        MenuDown = Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S);
        MenuLeft = Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A);
        MenuRight = Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D);

        Confirm = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);
        BackOrPause = Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.P);
    }
}