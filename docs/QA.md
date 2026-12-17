# Quality record

What has been checked, how, and what still needs a person with a phone.

## Automated, run on every push (CI)

| Check | What it proves |
|---|---|
| `dotnet build tools/verify/Core.csproj` | Core and Content compile with no engine references. |
| `dotnet test tools/Tests` (59 tests) | Flight model: launch curve, range, focus drain, lock and re-arm, steering (a short drag steers firmly, no overshoot), prediction matches the simulation. Impacts: armour, penetration, ricochets, glass, terrain. Scoring: headshots, multi-kills, chain links, bystander penalty. Progression: era gating, stars, coins, upgrades, loadouts, cosmetics, save repair, deterministic dailies. Campaign: 6 eras × 20 missions, a boss closing each era, every mission valid, every title unique, every reward real. GIF encoder round-trips through a decoder. Terrain triangulation covers the polygon. |
| `tools/level.sh all validate` | Every mission (140: the launch campaign and Pyramid Schemes): geometry, wiring, objectives that match the mission type, optional objectives that can actually be achieved, exactly one relic, no overlapping bodies, and an open route from the archer to every required target. **0 errors, 0 warnings.** |
| `tools/Playtest verify all --strict` | Replays the recorded winning shots for every mission (`tools/Playtest/solutions/`) from a fresh level. Every mission must still be won. |
| `tools/Playtest idle all --strict` | Every mission rebuilt on Box2D (the engine under Unity's Physics2D) with the game's own rules. Nothing breaks, falls, explodes or dies untouched. Every march route is walkable for three minutes with no wall, drop, hazard or loose prop across it. See [PLAYTEST.md](PLAYTEST.md). |
| AudioTool | Every sound, track and sting: no NaN, silence, clipping or DC offset; seamless loops; stereo width; pitch-set sanity; byte-identical output across threads. |

## Checked during development (not in CI)

- **Runtime compile.** `tools/verify/Game.csproj` builds the whole runtime against the real Unity 6000.3 engine and UI assemblies for the editor, Android and iOS, with zero warnings. This needs the engine assemblies extracted locally; see the project file.
- **Playtest bot** (`tools/Playtest play all`): a headless Box2D copy of the runtime rules, with an automated archer at base stats using standard arrows only. Latest run: 65 of 120 missions solved, 156 of 360 stars, 0 idle problems, 0 errors, and 2 setups that move once disturbed (wood pieces near (103, 13) and a log near (174.6, 23)). Box2DSharp is not thread-safe, so missions run in parallel child processes; `--serial` runs them one at a time.
- **Art.** Every generator asserts every file name and pixel size against `docs/ART_PIPELINE.md`. The character rigs were assembled from their sheets using the runtime's own anchors and inspected visually. Tiling strips were seam-checked.
- **Difficulty curve** (`tools/level.sh all shots`): the share of objectives reachable by a plain unsteered arc at base stats falls across each era. Across all eras it is 52% for missions 1–5, 24% for 6–12, 16% for 13–19, and 42% for the bosses, which open with one obvious hit. By era: Medieval 37%, Prehistoric 16%, Roman 54%, West 30%, Sixties 27%, Future 6%.
  *Balance note:* Prehistoric plays harder than its place as era 2 suggests (its caves force steering), and Roman plays easier than era 3. Playtest both before release; the cheapest fixes are mission order within the eras, extra Focus pickups, or swapping Prehistoric and Roman in `EraDefs` order.

- **Headless playtest** (`tools/Playtest play all`, `mech all`): an automated player plays every mission at base stats with standard arrows. Separately, every rope, loose rock, explosive, weak support, flammable and switch is tried on its own. Results, and the bugs fixed because of them, are in [PLAYTEST_REPORT.md](PLAYTEST_REPORT.md).

## Needs a device: not yet verified

This environment has no Unity licence. The game has been compiled and played headless on Box2D (above), but not yet played on a device. Before release:

1. **Physics feel.** The headless playtest uses the same engine but not Unity's exact settings (solver iterations, contact offsets, interpolation). Confirm in the editor: rope bridges under load, catapult releases, ragdolls on moving vehicles, and hinge limit directions. One-sided limits were found backwards headless; all are now symmetric. Also check crush damage against the hit points of timber objectives. Mission reports list the specific setups to check: see the comments at the top of each `Content/Eras/*.cs` file.
2. **Each mission's primary solution.** Play every mission once at base stats with standard arrows. The shot solver shows that targets are reachable, not that a contraption fires.
3. **Performance.** Profile on a low-end Android (Mali-G52 class) at the "Balanced" tier. Watch the atlas packing time on load, the audio first-run render (about 4–6 s of worker time on first launch, cached after that), and the per-frame `Level.UpdateStreaming`.
4. **Screens.** Check 16:9, 19.5:9 and 4:3 (iPad) with notches. The UI uses a safe-area root and a 1920×1080 reference matched on height.
5. **Cinematics.** Time the first-visit intro on a typical mission (about 6–9 s before the skip). Check that the final-shot bullet time fires on the last mark and rarely on a miss, that the kill-cam stays fresh across a play session, that the title cards clear notches at 19.5:9, and that a tap always skips straight to the bow.
6. **Audio mix.** Listen on phone speakers: music level against effects, and whether the hero motif is recognisable across eras.
7. **Monetisation.** Connect the real store and advert providers (see MONETISATION.md) and test purchase, restore and reward flows on TestFlight and Play internal testing.

## Mobile performance assessment (December 2026)

This was a code review of every per-frame path plus measurements from the content and tools. It is not a device profile: there is no Unity licence here. Use it to decide what to profile first on a phone.

**Scene load.** Missions are small. The median mission has 5 characters, 11 physics pieces, 1 rope and 1 zone. The heaviest are roman_19, sixties_08 and sixties_15 (12 characters each), west_19 (42 pieces), west_18 (8 ropes), future_19 (11 zones and the largest map, 350 × 84 m) and west_20 (5 movers). Every prop stays in the simulation, but resting bodies sleep, so only what is moving costs anything. Most of the cost comes from ragdolls, because a knocked-down character becomes several jointed bodies.

**Memory.** Only one era's art is in memory at a time.

| Item | Size |
|---|---|
| Runtime atlases (RGBA32) per era | Main about 2048², scenery 1024² to 2048×1024: about 20–24 MB |
| Backgrounds and tiles, all eras | 29.8 Mpx, about 12.6 MB at ASTC 6×6 |
| Replay frames (RGB565, 360 px wide, 15 fps, 9 s maximum) | 145 KB a frame at 16:9, so up to about 19.6 MB a clip. The current and best clips together can reach about 39 MB, plus up to 60 pooled frames (about 8.7 MB). |

The replay buffers are the largest single item. If low-end devices run short of memory, give the battery-saver tier a shorter or narrower clip.

**Garbage.** Ordinary play is now close to allocation-free:

- Replay capture used to allocate a new 145 KB array for every frame, about 2 MB/s of garbage during shots. Frame buffers from discarded shots are now reused.
- The scenery overlay array and the HUD timer string used to be rebuilt every frame. They are now cached; the timer text changes once a second.
- No other `Update` loop allocates or uses LINQ.

**GPU fill rate.** Fill rate is the main risk on Mali and PowerVR phones.

- The time-of-day tint, focus tint and vignette used to be drawn every frame as three blended full-screen quads. Now each is drawn only while it is visible, which in daylight outside focus means just the vignette.
- Effect particles are capped at 3,120 in total across 10 pooled systems, scaled by tier (×0.45, ×0.8, ×1).
- Weather is capped at 600 particles and is off in battery saver.
- Debris is capped at 24, 60 or 110 pieces by tier.

**CPU per frame.**

- Rope line renderers now rebuild only when an end moves.
- Button press effects go idle once settled. Before, they rewrote every button's scale every frame.
- The aim guide does at most 17 line casts against a fixed layer mask, and only while aiming.
- The HUD's per-frame elements are on their own nested canvases: score pops and the touch indicators no longer force the main HUD canvas to rebuild.
- Cinematics are cheap. The letterbox is two black quads on a nested canvas and changes only while it moves. Title cards exist only while they are on screen. The final-shot check is one ray cast per frame, and only while the last mark is the only one left.

**What to profile first on a device**, most likely problems first:

1. **Replay camera.** It renders the scene a second time at 15 Hz into a 360-pixel-wide texture. Devices without async GPU readback (some GLES 3.0 Android) fall back to `ReadPixels`, which stalls the GPU. That path already records at half rate. If it still causes frame-time spikes, switch replay capture off in battery saver.
2. **Overdraw in busy scenes.** Watch fire, smoke and explosions over full parallax with weather, at the balanced tier.
3. **Mission load.** Atlas packing runs on every mission load. The audio cache renders once, on the first launch, taking about 4–6 s of worker time.
4. **Physics spikes.** Watch big chain reactions, with many ragdolls at once plus debris, in roman_19, sixties_15 and west_19.
5. **Characters off screen.** They keep animating, because their hitboxes follow the animation. With at most 12 per mission this is cheap, but they could be throttled if the profiler shows it.

Frame rate: 60 fps (30 in battery saver), with the physics step fixed at 60 Hz.
