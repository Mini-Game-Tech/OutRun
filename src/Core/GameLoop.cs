using OutRun.Config;
using OutRun.Procedural;
using OutRun.Rendering;
using OutRun.Simulation;
using Raylib_cs;

namespace OutRun.Core;

public sealed class GameLoop : IDisposable
{
    private readonly GameSettings _settings = new();
    private readonly InputController _input = new();
    private readonly RaceSession _session = new();
    private readonly AssetRegistry _assets;
    private readonly WorldSimulation _world;
    private readonly ScreenRenderer _renderer;
    private readonly SynthAudioEngine _audio;

    private GameState _state = GameState.MainMenu;
    private int _mainMenuIndex;
    private int _optionsIndex;
    private float _countdownTimer;
    private float _demoScrollZ;
    private bool _shouldExit;

    public GameLoop()
    {
        _assets = new AssetRegistry();
        _world = new WorldSimulation();
        _renderer = new ScreenRenderer(_assets);
        _audio = new SynthAudioEngine(_assets, _settings);
        _world.Reset(_settings.Difficulty); // prebuild track for menu background
    }

    public void Run()
    {
        Raylib.SetMasterVolume(_settings.MasterVolume);

        while (!Raylib.WindowShouldClose() && !_shouldExit)
        {
            float dt = MathF.Min(Raylib.GetFrameTime(), 0.05f);
            _input.Update();

            Update(dt);
            Draw();
        }
    }

    private void Update(float dt)
    {
        _audio.Update(dt, _state, _world.Player.SpeedRatio);

        switch (_state)
        {
            case GameState.MainMenu:
                UpdateDemoBackground(dt);
                UpdateMainMenu();
                break;

            case GameState.HowToPlay:
                UpdateDemoBackground(dt);
                if (_input.BackOrPause || _input.Confirm)
                {
                    Raylib.PlaySound(_assets.MenuSelectSound);
                    _state = GameState.MainMenu;
                }
                break;

            case GameState.Options:
                UpdateDemoBackground(dt);
                UpdateOptionsMenu();
                break;

            case GameState.Countdown:
                _countdownTimer -= dt;
                if (_countdownTimer <= 0f)
                {
                    _state = GameState.Racing;
                    Raylib.PlaySound(_assets.GoSound);
                }
                break;

            case GameState.Racing:
                if (_input.BackOrPause)
                {
                    _state = GameState.Paused;
                    return;
                }

                var events = _world.Update(dt, _input, _settings.Difficulty);
                if (events.Crashed) Raylib.PlaySound(_assets.CrashSound);
                if (events.Skidding) _audio.TriggerSkid();

                bool checkpointReached = _session.Update(dt, _world.Player.Speed, _settings.Difficulty);
                if (checkpointReached) Raylib.PlaySound(_assets.CheckpointSound);

                if (_session.IsTimeOut)
                {
                    _state = GameState.GameOver;
                    Raylib.PlaySound(_assets.GameOverSound);
                }
                break;

            case GameState.Paused:
                if (_input.BackOrPause)
                    _state = GameState.Racing;
                else if (Raylib.IsKeyPressed(KeyboardKey.M))
                    _state = GameState.MainMenu;
                break;

            case GameState.GameOver:
                if (_input.Confirm)
                    StartNewRace();
                else if (_input.BackOrPause)
                    _state = GameState.MainMenu;
                break;
        }
    }

    private void UpdateDemoBackground(float dt)
    {
        // Fa scorrere la pista in background mentre sei nei menu!
        _demoScrollZ += 11000f * dt;
        _world.UpdateDemoCamera(_demoScrollZ);
    }

    private void UpdateMainMenu()
    {
        const int optionCount = 4;
        if (_input.MenuUp)
        {
            _mainMenuIndex = (_mainMenuIndex - 1 + optionCount) % optionCount;
            Raylib.PlaySound(_assets.MenuMoveSound);
        }
        else if (_input.MenuDown)
        {
            _mainMenuIndex = (_mainMenuIndex + 1) % optionCount;
            Raylib.PlaySound(_assets.MenuMoveSound);
        }

        if (_input.Confirm)
        {
            Raylib.PlaySound(_assets.MenuSelectSound);
            switch ((MainMenuOption)_mainMenuIndex)
            {
                case MainMenuOption.Gioca:
                    StartNewRace();
                    break;
                case MainMenuOption.ComeGiocare:
                    _state = GameState.HowToPlay;
                    break;
                case MainMenuOption.Opzioni:
                    _optionsIndex = 0;
                    _state = GameState.Options;
                    break;
                case MainMenuOption.Esci:
                    _shouldExit = true;
                    break;
            }
        }
    }

    private void UpdateOptionsMenu()
    {
        const int totalRows = 5; // Volume, Musica, Difficoltà, Effetto CRT, Indietro
        if (_input.MenuUp)
        {
            _optionsIndex = (_optionsIndex - 1 + totalRows) % totalRows;
            Raylib.PlaySound(_assets.MenuMoveSound);
        }
        else if (_input.MenuDown)
        {
            _optionsIndex = (_optionsIndex + 1) % totalRows;
            Raylib.PlaySound(_assets.MenuMoveSound);
        }

        switch (_optionsIndex)
        {
            case 0: // Volume Master
                if (_input.MenuLeft || _input.MenuRight)
                {
                    float delta = _input.MenuRight ? 0.1f : -0.1f;
                    _settings.MasterVolume = Math.Clamp(MathF.Round((_settings.MasterVolume + delta) * 10f) / 10f, 0f, 1f);
                    Raylib.SetMasterVolume(_settings.MasterVolume);
                    Raylib.PlaySound(_assets.MenuMoveSound);
                }
                break;

            case 1: // Musica Synthwave
                if (_input.MenuLeft || _input.MenuRight || _input.Confirm)
                {
                    _settings.MusicEnabled = !_settings.MusicEnabled;
                    Raylib.PlaySound(_assets.MenuSelectSound);
                }
                break;

            case 2: // Difficoltà
                if (_input.MenuLeft || _input.MenuRight || _input.Confirm)
                {
                    int dir = _input.MenuLeft ? -1 : 1;
                    int next = ((int)_settings.Difficulty + dir + 3) % 3;
                    _settings.Difficulty = (DifficultyLevel)next;
                    Raylib.PlaySound(_assets.MenuSelectSound);
                }
                break;

            case 3: // Effetto CRT / Scanlines
                if (_input.MenuLeft || _input.MenuRight || _input.Confirm)
                {
                    _settings.CrtEffectEnabled = !_settings.CrtEffectEnabled;
                    Raylib.PlaySound(_assets.MenuSelectSound);
                }
                break;

            case 4: // Torna al menu
                if (_input.Confirm)
                {
                    Raylib.PlaySound(_assets.MenuSelectSound);
                    _state = GameState.MainMenu;
                }
                break;
        }

        if (_input.BackOrPause)
        {
            Raylib.PlaySound(_assets.MenuSelectSound);
            _state = GameState.MainMenu;
        }
    }

    private void StartNewRace()
    {
        _session.Reset(_settings.Difficulty);
        _world.Reset(_settings.Difficulty);
        _countdownTimer = 3.0f;
        _state = GameState.Countdown;
    }

    private void Draw()
    {
        Raylib.BeginDrawing();
        _renderer.Render(_state, _world, _session, _settings, _mainMenuIndex, _optionsIndex, _countdownTimer);
        Raylib.EndDrawing();
    }

    public void Dispose()
    {
        _audio.Dispose();
        _assets.Dispose();
    }
}