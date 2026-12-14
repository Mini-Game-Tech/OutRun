// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");

/*OutrunGame/
   ├── OutrunGame.sln
   ├── publish/                              # Output build self-contained (linux-x64, win-x64)
   └── src/
       └── OutrunGame.Client/
           ├── OutrunGame.Client.csproj
           ├── Program.cs                    # Entry point, InitWindow, InitAudioDevice, cleanup finale
           ├── Config/
           │   ├── DisplayConfig.cs          # Risoluzione, target FPS, scaling interno
           │   ├── PhysicsConfig.cs          # Accelerazione, sterzo, attrito, fuoristrada, collisioni
           │   └── TrackConfig.cs            # Lunghezza segmento, FOV, distanza camera, curve/salite
           ├── Core/
           │   ├── GameLoop.cs             # Ciclo principale Update/Draw e macchina a stati
           │   ├── GameState.cs            # Stato corrente (Title, Countdown, Racing, GameOver)
           │   ├── RaceSession.cs          # Tempo rimanente, checkpoint, distanza, punteggio, velocità
           │   └── InputController.cs        # Lettura tastiera/controller e mappatura comandi
           ├── Simulation/
           │   ├── WorldSimulation.cs      # Orchestrazione tick simulazione di pista, auto e traffico
           │   ├── RoadSegment.cs          # Dati segmento: indice, curve, y, larghezza, colori, sprite
           │   ├── TrackBuilder.cs         # Generazione procedurale del tracciato (rettilinei, curve, colline)
           │   ├── PlayerCar.cs            # Posizione X/Z, velocità, sterzo, drift, stato off-road
           │   ├── TrafficCar.cs           # Veicoli rivali/traffico con corsia, velocità e collisione
           │   └── SceneryItem.cs          # Palme, cartelli, rocce con offset laterale e scala
           ├── Procedural/
           │   ├── AssetRegistry.cs        # Inizializzazione e rilascio centralizzato (IDisposable)
           │   ├── TextureFactory.cs       # Generazione Image -> Texture2D (auto, sprite, icone)
           │   ├── SoundFactory.cs         # Generazione Wave -> Sound (collisione, checkpoint, freno)
           │   └── SynthAudioEngine.cs     # Sintesi continua/modulata (motore, synthwave / AudioStream)
           └── Rendering/
               ├── ScreenRenderer.cs       # Coordinamento disegno frame e gestione buffer/layer
               ├── SkyAndHorizonRenderer.cs# Cielo tramonto/notte, sole/griglia e montagne con parallasse
               ├── RoadRenderer.cs         # Proiezione prospettica segmenti, asfalto, bordi, strisce
               ├── EntityRenderer.cs       # Disegno sprite e veicoli ordinati per profondità (painter's algorithm)
               └── HudRenderer.cs          # Tachimetro, timer, punteggio, checkpoint, schermate stato
*/