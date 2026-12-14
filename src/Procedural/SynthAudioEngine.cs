using OutRun.Config;
using OutRun.Core;
using Raylib_cs;

namespace OutRun.Procedural;

public sealed class SynthAudioEngine : IDisposable
{
    private readonly AssetRegistry _assets;
    private readonly GameSettings _settings;
    private bool _musicStarted;
    private bool _engineStarted;
    private float _skidCooldown;

    public SynthAudioEngine(AssetRegistry assets, GameSettings settings)
    {
        _assets = assets;
        _settings = settings;

        Raylib.SetMusicVolume(_assets.MusicLoop, 0.45f);
        Raylib.SetMusicVolume(_assets.EngineLoop, 0.35f);
        Raylib.SetSoundVolume(_assets.CrashSound, 0.7f);
        Raylib.SetSoundVolume(_assets.CheckpointSound, 0.7f);
        Raylib.SetSoundVolume(_assets.MenuMoveSound, 0.5f);
        Raylib.SetSoundVolume(_assets.MenuSelectSound, 0.55f);
    }

    public void Update(float dt, GameState state, float speedRatio)
    {
        if (_skidCooldown > 0f) _skidCooldown -= dt;

        bool inRace = state == GameState.Racing || state == GameState.Countdown || state == GameState.Paused;

        // Music
        if (_settings.MusicEnabled && inRace)
        {
            if (!_musicStarted)
            {
                Raylib.PlayMusicStream(_assets.MusicLoop);
                _musicStarted = true;
            }
            Raylib.UpdateMusicStream(_assets.MusicLoop);
            float targetPitch = 0.96f + speedRatio * 0.08f;
            Raylib.SetMusicPitch(_assets.MusicLoop, targetPitch);
        }
        else if (_musicStarted)
        {
            Raylib.StopMusicStream(_assets.MusicLoop);
            _musicStarted = false;
        }

        // Engine loop
        if (inRace)
        {
            if (!_engineStarted)
            {
                Raylib.PlayMusicStream(_assets.EngineLoop);
                _engineStarted = true;
            }
            Raylib.UpdateMusicStream(_assets.EngineLoop);
            float enginePitch = 0.65f + speedRatio * 1.35f;
            Raylib.SetMusicPitch(_assets.EngineLoop, enginePitch);
            Raylib.SetMusicVolume(_assets.EngineLoop, state == GameState.Paused ? 0.08f : 0.28f + speedRatio * 0.18f);
        }
        else if (_engineStarted)
        {
            Raylib.StopMusicStream(_assets.EngineLoop);
            _engineStarted = false;
        }
    }

    public void TriggerSkid()
    {
        // Reuse crash sound at lower volume as skid cue with cooldown to avoid spam
        if (_skidCooldown > 0f) return;
        _skidCooldown = 0.25f;
        Raylib.SetSoundVolume(_assets.CrashSound, 0.25f);
        Raylib.PlaySound(_assets.CrashSound);
        Raylib.SetSoundVolume(_assets.CrashSound, 0.7f);
    }

    public void Dispose()
    {
        if (_musicStarted) Raylib.StopMusicStream(_assets.MusicLoop);
        if (_engineStarted) Raylib.StopMusicStream(_assets.EngineLoop);
    }
}
