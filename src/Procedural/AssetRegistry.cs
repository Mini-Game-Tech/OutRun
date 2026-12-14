using OutRun.Simulation;
using Raylib_cs;

namespace OutRun.Procedural;

public sealed class AssetRegistry : IDisposable
{
    public Texture2D PlayerCar { get; }
    public Texture2D TrafficCyan { get; }
    public Texture2D TrafficAmber { get; }
    public Texture2D TrafficViolet { get; }
    public Texture2D PalmTree { get; }
    public Texture2D BillboardCoast { get; }
    public Texture2D BillboardSunset { get; }
    public Texture2D Logo { get; }
    public Texture2D Sky { get; }
    public Texture2D Sun { get; }
    public Texture2D MountainFar { get; }
    public Texture2D MountainNear { get; }
    public Texture2D HorizonGrid { get; }

    public Sound MenuMoveSound { get; }
    public Sound MenuSelectSound { get; }
    public Sound CrashSound { get; }
    public Sound CheckpointSound { get; }
    public Sound GameOverSound { get; }
    public Sound CountdownBeepSound { get; }
    public Sound GoSound { get; }

    public Music MusicLoop { get; }
    public Music EngineLoop { get; }

    public AssetRegistry()
    {
        PlayerCar = TextureFactory.CreatePlayerCarTexture();
        TrafficCyan = TextureFactory.CreateTrafficCarTexture(TrafficVariant.CyanSport);
        TrafficAmber = TextureFactory.CreateTrafficCarTexture(TrafficVariant.AmberCoupe);
        TrafficViolet = TextureFactory.CreateTrafficCarTexture(TrafficVariant.VioletSedan);
        PalmTree = TextureFactory.CreatePalmTreeTexture();
        BillboardCoast = TextureFactory.CreateBillboardTexture("COAST RUN", "FOLLOW THE SUN", new Color(0, 245, 212, 255));
        BillboardSunset = TextureFactory.CreateBillboardTexture("SUNSET 88", "NEON DREAMS", new Color(255, 70, 190, 255));
        Logo = TextureFactory.CreateLogoTexture();
        Sky = TextureFactory.CreateSkyTexture(1280, 420);
        Sun = TextureFactory.CreateSunTexture(320);
        MountainFar = TextureFactory.CreateMountainTexture(1600, 260, new Color(40, 16, 70, 255), 11);
        MountainNear = TextureFactory.CreateMountainTexture(1600, 260, new Color(20, 8, 45, 255), 29);
        HorizonGrid = TextureFactory.CreateGridTexture(256);

        MenuMoveSound = SoundFactory.CreateTone(520f, 0.06f, 0.35f, 2, 8f, false);
        MenuSelectSound = SoundFactory.CreateTone(880f, 0.12f, 0.4f, 3, 5f, false);
        CrashSound = SoundFactory.CreateSweep(180f, 45f, 0.35f, 0.55f, true);
        CheckpointSound = SoundFactory.CreateCheckpoint();
        GameOverSound = SoundFactory.CreateSweep(440f, 90f, 0.9f, 0.5f, false);
        CountdownBeepSound = SoundFactory.CreateCountdownBeep(false);
        GoSound = SoundFactory.CreateCountdownBeep(true);

        MusicLoop = SoundFactory.CreateMusicLoop(118f, 4);
        EngineLoop = SoundFactory.CreateEngineLoop();
    }

    public Texture2D GetTrafficTexture(TrafficVariant variant) => variant switch
    {
        TrafficVariant.CyanSport => TrafficCyan,
        TrafficVariant.AmberCoupe => TrafficAmber,
        _ => TrafficViolet
    };

    public void Dispose()
    {
        Raylib.UnloadTexture(PlayerCar);
        Raylib.UnloadTexture(TrafficCyan);
        Raylib.UnloadTexture(TrafficAmber);
        Raylib.UnloadTexture(TrafficViolet);
        Raylib.UnloadTexture(PalmTree);
        Raylib.UnloadTexture(BillboardCoast);
        Raylib.UnloadTexture(BillboardSunset);
        Raylib.UnloadTexture(Logo);
        Raylib.UnloadTexture(Sky);
        Raylib.UnloadTexture(Sun);
        Raylib.UnloadTexture(MountainFar);
        Raylib.UnloadTexture(MountainNear);
        Raylib.UnloadTexture(HorizonGrid);

        Raylib.UnloadSound(MenuMoveSound);
        Raylib.UnloadSound(MenuSelectSound);
        Raylib.UnloadSound(CrashSound);
        Raylib.UnloadSound(CheckpointSound);
        Raylib.UnloadSound(GameOverSound);
        Raylib.UnloadSound(CountdownBeepSound);
        Raylib.UnloadSound(GoSound);

        Raylib.UnloadMusicStream(MusicLoop);
        Raylib.UnloadMusicStream(EngineLoop);
    }
}
