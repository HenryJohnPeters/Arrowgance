# Architecture

## Principles

- **Rules don't depend on the engine.** Flight, impacts, scoring, progression, validation and
  audio synthesis live in `Core`, which cannot see `UnityEngine`. That keeps the game's feel
  unit-testable and tunable from the command line. Each mission is plain data that a tool can
  validate and render, and all the balance numbers live in one file (`Core/Data/Balance.cs`).
- **Everything is generated, nothing hand-wired.** No scenes to merge, no prefabs to break, no
  binary assets that need an editor to change. Missions are C#. Art is SVG-from-code rasterised
  to PNG. Audio is synthesised at runtime and cached. The UI is built in code.
- **One cause per event.** Every damaging event carries a `Cause` that counts how many hand-offs
  separate it from the player's arrow. That one idea turns physics into scoring: a direct hit, an
  environmental kill, a ricochet, a five-link chain reaction.

## Runtime flow

```
Game.Boot (before the first scene)
 ├─ SaveService ─ Profile (Core)          offline, atomic, checksummed, with a backup
 ├─ AudioService ─ SfxBank / MusicBank    synthesised on worker threads, PCM cached on disk
 ├─ FxSystem                              pooled particle bursts, flashes, rings, bolts
 ├─ TimeControl                           owns Time.timeScale: focus, hit-stop, kill-cam, pause
 ├─ CameraRig                             critically damped "wanted framing" + trauma shake
 └─ GameFlow ─ UiKit screens              splash → menu → timeline → card → session → results
                    │
                    └─ MissionSession     aim → flight → aftermath per arrow; objectives, clock, replay
                         ├─ Level         builds MissionDef → GameObjects over several frames
                         ├─ Archer        slingshot aiming, trajectory guide, bow animation
                         ├─ ArrowController  Core.ArrowFlight + swept collision + Core.Impact
                         ├─ Director      directed moments: intro titles, final shot, kill-cam, verdict
                         └─ ReplayRecorder   low-res second camera → RGB565 frames → GIF
```

## Direction

`Director` makes the moments that decide a contract look like a film. It asks the camera for
framings, the clock for slow motion and the mixer to muffle. It tells the HUD to show letterbox
bars and titles and to fade out its gauges. Ordinary aiming and flight are left alone.

| Moment | When | What happens |
|---|---|---|
| Opening titles | First visit to a mission | A wide establishing shot under the contract's title. Then a close-up of each mark (boss, up to two targets, a captive), with a name card and the character's own line, slightly slowed. Then the long pan back to the archer. Tap to skip. Retries and dailies get one look at the mark and the pan. |
| Final shot | The arrow is about 0.2 s of flight from the last mark | The world drops to 15% speed and the camera rides the arrow in at a 3° Dutch angle. |
| Kill-cam | The contract is settled | The camera closes on whatever settled it and follows a falling body, then eases out. |
| Boss turn | A boss changes phase | Bars, a beat of slow motion and a hard look at the boss. The boss bar stays visible. |
| Verdict | Won or lost | "Contract fulfilled" is stamped over a slow push-in; "Contract failed" over a slow pull-back. |

Every directed moment lasts under three seconds, apart from the skippable intro. The camera's
tilt and handheld sway are reset when the session ends. The scene overlays follow the real
camera transform, so a tilted or shaken view never shows their edges.

## The arrow

`Core.ArrowFlight` integrates the flight: gravity, quadratic drag, wind, zone modifiers, focus,
and steering towards the drag direction at a rate set in degrees per **real** second.
`Game.ArrowController` runs one step per frame and sweeps the segment between positions:

1. ray cast against everything an arrow can hit (terrain, props, characters, switches);
2. segment intersection against every rope;
3. entry test against active lasers, barriers and portals;
4. pickups along the path.

The nearest event is resolved through `Core.Impact` (stick, pierce, ricochet, shatter, deflect),
and the arrow carries on along the same step if it can. Up to six events can happen in one frame,
so no speed is fast enough to tunnel through anything. Props use Box2D continuous collision for
heavy and round bodies.

## The world

| Class | Responsibility |
|---|---|
| `Piece` | A prop: hit points with material resistances, fire (burn, spread, burn ropes), fuses and detonation, freezing, breaking into pooled debris, freeing cage occupants, crush damage and cause hand-off on collision, wiring actuation. |
| `Rope` | A max-distance joint, drawn as a sagging line and cut by any segment crossing it. Chains need a piercing or explosive arrow, a blast, or a very fast hit. |
| `HingeLink` | A pin joint with optional limits, motor, latch (released by wiring) and break force. |
| `Mover` | A kinematic path follower (trains, lifts, hover pads) with ping-pong, loop or once modes. |
| `Zone` | Rectangle rules: wind, water (buoyancy, drowning, puts out fire), lava, lasers, barriers, electricity, fire, tar, gravity, conveyors, portals. Blinking or switchable. |
| `SwitchObj` | Lever, button, plate, gong or tripwire, running delayed action lists. |
| `Explosion` | Blast with shelter checks, shove, ignition, rope cutting, loosening precarious pieces; frost and shock variants. |
| `Actor` | Kinematic puppet with a small state machine (idle, patrol, march, sleep, sit, busy, sentry, alarmed, caged, freed). It hands off to a jointed ragdoll when knocked down or killed, and gets back up if it survives. Boss phases, barks, burning, drowning, hazards. |
| `ActorRig` | Builds characters from fixed-layout sprite sheets and animates them procedurally, so walking, running, panicking, sitting and aiming need no animation assets. |
| `Scenery` | Sky gradient from era colours, sun or moon, clouds, three parallax layers, weather particles, and a tint for time of day and focus. |

`Level.IsCalm` decides when a shot's consequences have finished. It checks for moving bodies,
burning pieces, lit fuses, pending delayed actions and tumbling ragdolls, with a time limit. The
next arrow is handed over only then, so chain reactions get to finish.

## Performance

- **Object pooling:** particles are emitted into one shared system per texture. Flashes, rings,
  bolts and debris come from pools. Debris is capped per quality tier.
- **Continuous collision** only where it matters: heavy and round props, ragdoll torsos. Arrows
  use their own swept tests.
- **Physics culling:** resting dynamic bodies more than about 46 m from the camera, the arrow and
  anything moving are removed from the simulation until something comes near.
- **Level streaming:** scenery and wildlife are switched off outside a margin around the camera.
  Levels build over several frames behind the loading screen.
- **Sprite atlases:** each era's props, cast, gear and effects are packed into runtime atlases
  when a mission loads. Backgrounds and tiles stay separate (they tile) and use ASTC compression.
- **Slow motion** scales the physics step together with time scale, so it stays smooth rather
  than stepping.
- **Quality tiers:** battery saver (30 fps, fewer particles, no weather), balanced, spectacular.
- **No garbage during play:** replay frame buffers are reused between shots, and the HUD updates
  text only when it changes.
- **Overdraw:** the full-screen tint and focus overlays are switched off while transparent.
  Static ropes don't rebuild their line meshes.
- **UI batching:** score pops and the touch indicators have their own nested canvases, so they
  don't make the main HUD canvas rebuild. Button press effects go idle once settled.

## Saves

`SaveService` writes JSON wrapped in an envelope with an FNV-1a checksum. It writes to a temporary
file, moves the previous good save to `save.bak`, then swaps the new file in. On load it takes the
newest file that passes its checksum. Older and damaged saves are repaired by
`Profile.Sanitise`. Saving happens two seconds after the last change, and immediately on pause, on
quit, and after anything bought.

## Extending

- New era: see [ADDING_AN_ERA.md](ADDING_AN_ERA.md).
- New prop or character: one line in `PropCatalog` or `ActorCatalog`, plus its art.
- New arrow type: add it to `ArrowType`, `Balance.Arrows`, `Impact.TypePenetration`/`TypeDamage`,
  `ArrowController.ApplyElemental`, and draw its art and icon.
