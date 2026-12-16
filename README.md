# Arrow Dynamics: Hood Behaviour

*Fire recklessly. Steer responsibly.*

A 2D side-scrolling mobile archery game for iOS and Android, built in Unity 6. You play an unnamed
medieval mercenary whose enchanted bow bends time and keeps dropping him somewhere else in history.
Drag back to draw and release to fire. Once the arrow is in the air, hold the screen to slow time
and drag to steer it. Each era is a chapter of 20 contracts. The launch campaign has six, 120 contracts
in total: Medieval Mayhem, Prehistoric Problems, Roman Ruin, Wild West, Criminal Sixties and Future
Imperfect. The Extended Warranty (£4.99) adds premium eras on their own track, starting with
Pyramid Schemes on the Nile; they open once the Medieval boss is beaten.

## Previews

Composited from real mission data and the game's own art by `tools/art/preview_scene.cjs` and `preview_menu.cjs`. They follow the runtime's camera, sky, parallax, sorting, character rig and HUD layout, but they are mock-ups, not engine captures.

| | |
|---|---|
| ![Main menu](docs/previews/01_main_menu.jpg) | ![Aiming in the first contract](docs/previews/02_medieval_aiming.jpg) |
| ![Slow-motion shot at a chandelier rope](docs/previews/03_medieval_chandelier.jpg) | ![Chief Grok](docs/previews/04_prehistoric_boss.jpg) |
| ![The Colosseum](docs/previews/05_roman_colosseum.jpg) | ![Calloway's train](docs/previews/06_west_train_boss.jpg) |
| ![A London building site](docs/previews/07_sixties_building_site.jpg) | ![A sky-bridge in New Croydon](docs/previews/08_future_skybridge.jpg) |

![The cast](docs/previews/09_cast.jpg)

![Directed moments: opening titles, a target's name card, a boss's entrance, the final shot](docs/previews/10_cinematics.jpg)

## Opening the project

1. Install **Unity 6000.3** (see `ProjectSettings/ProjectVersion.txt`) with the Android and/or iOS build modules.
2. Open this folder in Unity Hub. On first import, `ProjectSetup` configures the rest:
   - creates the stage scene and the build settings
   - sets landscape orientation, IL2CPP, the bundle id and the app icon
   - applies texture import rules to the generated art
3. Press Play in `Assets/ArrowDynamics/Scenes/Main.unity`. Before the scene loads, the game builds itself (`Game.Boot`): services, camera and UI are all created in code, so no scene wiring is needed.

Menu **Arrow Dynamics →** has *Configure Project*, *Validate All Missions*, *Open Save Folder* and
*Delete Save and Audio Cache*.

### Builds

```
Unity -batchmode -quit -projectPath . -executeMethod ArrowDynamics.EditorTools.Builds.Android   # AAB=1 for an app bundle
Unity -batchmode -quit -projectPath . -executeMethod ArrowDynamics.EditorTools.Builds.IOS
```

Every player build runs the mission validator first and fails if any mission has an error.

## Layout

| Path | What it is |
|---|---|
| `Assets/ArrowDynamics/Core` | Engine-independent rules: data model, level DSL, flight model, impact rules, scoring, progression and saves, achievements, daily challenges, validator, GIF encoder, procedural audio synthesis. No `UnityEngine` references (`noEngineReferences`). |
| `Assets/ArrowDynamics/Content` | The six launch eras, the premium eras and their missions, written as C# data with `MissionBuilder`. |
| `Assets/ArrowDynamics/Game` | Unity runtime: boot, services (save, audio, sprites/atlases, haptics, ads/store seams, sharing), world simulation (pieces, ropes, hinges, movers, zones, switches, explosions, fire), characters and ragdolls, arrows, camera, mission session, replays, UI. |
| `Assets/ArrowDynamics/Monetisation` | Unity IAP and AdMob adapters (compiled only when those packages are installed). |
| `Assets/ArrowDynamics/Editor` | Project setup, art import rules, build gate and build entry points. |
| `Assets/ArrowDynamics/Tests/EditMode` | NUnit suite for Core and Content. |
| `Assets/ArrowDynamics/Resources/Art` | Generated sprites, sheets, backgrounds, tiles, effects and UI art. |
| `Assets/ArrowDynamics/Resources/Fonts` | Almendra and Alegreya Sans (SIL OFL; licences alongside). |
| `tools/` | Command-line tooling that needs no Unity install (see below). |
| `docs/` | Level design guide, art pipeline spec, architecture, monetisation. |

## Tooling without Unity

Requires the .NET 8 SDK and Node 18+ with Playwright/Chromium.

```
dotnet test tools/Tests                          # the EditMode suite under plain .NET
tools/level.sh all validate                      # validate every mission
tools/level.sh Roman render out 7                # SVG blueprint of roman_07 (node tools/svg2png.cjs for PNG)
tools/level.sh all catalog                       # every prop, scenery item and character
dotnet run --project tools/AudioTool -- out/     # render and measure every sound and track
node tools/art/gen_<group>.cjs                   # regenerate a group of art (props, actors, ui, …)
```

`tools/verify/` compile-checks the runtime against the Unity engine assemblies. This catches API
mistakes without opening the editor. See the comment in `tools/verify/Game.csproj`.

## Documentation

- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md): how the pieces fit together, and the reasoning behind them.
- [docs/LEVEL_DESIGN.md](docs/LEVEL_DESIGN.md): authoring missions, and what every element does at runtime.
- [docs/ART_PIPELINE.md](docs/ART_PIPELINE.md): house style, and the file and sheet contract the runtime relies on.
- [docs/MONETISATION.md](docs/MONETISATION.md): the free game and the Royal Warrant (the full game, bought once), adverts, store products, the Unity IAP and AdMob adapters, and the release checklist.
- [docs/ADDING_AN_ERA.md](docs/ADDING_AN_ERA.md): step by step guide to a seventh chapter.
- [docs/PREMIUM_ERAS.md](docs/PREMIUM_ERAS.md): five premium eras and their 100 contracts; Pyramid Schemes is built, the rest are proposed.
