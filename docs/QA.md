# Quality record

What has been checked, how, and what still needs a person with a phone.

## Automated, run on every push (CI)

| Check | What it proves |
|---|---|
| `dotnet build tools/verify/Core.csproj` | Core and Content compile with no engine references. |
| `dotnet test tools/Tests` (38 tests) | Flight model: launch curve, range, focus drain, lock and re-arm, steering, prediction matches the simulation. Impacts: armour, penetration, ricochets, glass, terrain. Scoring: headshots, multi-kills, chain links, bystander penalty. Progression: era gating, stars, coins, upgrades, loadouts, cosmetics, save repair, deterministic dailies. Campaign: 6 eras × 20 missions, a boss closing each era, every mission valid, every title unique, every reward real. GIF encoder round-trips through a decoder. Terrain triangulation covers the polygon. |
| `tools/level.sh all validate` | Every mission (140: the launch campaign and Pyramid Schemes): geometry, wiring, objectives that match the mission type, optional objectives that can actually be achieved, exactly one relic, no overlapping bodies, and an open route from the archer to every required target. **0 errors, 0 warnings.** |
| `tools/Playtest verify all --strict` | Replays the recorded winning shots for every mission (`tools/Playtest/solutions/`) from a fresh level. Every mission must still be won. |
| `tools/Playtest idle all --strict` | Every mission rebuilt on Box2D (the engine under Unity's Physics2D) with the game's own rules. Nothing breaks, falls, explodes or dies untouched. Every march route is walkable for three minutes with no wall, drop, hazard or loose prop across it. See [PLAYTEST.md](PLAYTEST.md). |
| AudioTool | Every sound, track and sting: no NaN, silence, clipping or DC offset; seamless loops; stereo width; pitch-set sanity; byte-identical output across threads. |

## Checked during development (not in CI)

- **Runtime compile.** `tools/verify/Game.csproj` builds the whole runtime against the real Unity 6000.3 engine and UI assemblies for the editor, Android and iOS, with zero warnings. This needs the engine assemblies extracted locally; see the project file.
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
5. **Audio mix.** Listen on phone speakers: music level against effects, and whether the hero motif is recognisable across eras.
6. **Monetisation.** Connect the real store and advert providers (see MONETISATION.md) and test purchase, restore and reward flows on TestFlight and Play internal testing.
