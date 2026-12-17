# Headless playtest (`tools/Playtest`)

The game has no Unity licence in CI, so it is played here instead. `tools/Playtest` rebuilds
every mission on Box2D, the engine Unity's Physics2D wraps. It uses the game's own Core rules:
flight, focus, impacts, damage, scoring and credit. Then it checks each level and plays it.

It mirrors the runtime, so a rule changed in `Game/` must be changed in the matching `Sim*.cs`
file too:

| Runtime | Mirror |
|---|---|
| `Game/World/Level.cs`, `Piece.cs`, `Contraptions.cs`, `Zone.cs` | `SimWorld.cs`, `SimPieces.cs` |
| `Game/Actors/Actor.cs` | `SimActor.cs` |
| `Game/Arrow/ArrowController.cs` | `SimArrow.cs` |

Where a sim rule mirrors a runtime one, its comment usually says so (for example, "Mirror of Actor.Footing").

```sh
export PATH=/root/.dotnet:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1   # wherever .NET 8 lives
cd tools/Playtest && dotnet build -c Release
dotnet bin/Release/net8.0/Playtest.dll <command> [all|Era|mission_id ...] [flags]
```

Missions run in parallel child processes, one shard per core, because Box2D's statics are not
thread-safe. `--serial` runs everything in one process, which is easier to debug.

## Commands

| Command | What it does |
|---|---|
| `idle` | **Stability.** (1) The level as built, untouched for 8 s: nothing may break, fall, explode or die by itself. (2) Every body woken at once for 3 s: what settles more than 0.6 m is reported as *disturbed*. (3) Every march left alone for up to 3 minutes: no wall or drop across the route, no hazard in it, no prop shoved along it, nobody dying on the way, and everyone either arrives or fails the mission. Runs in CI with `--strict`. |
| `play` | **The bot plays every mission.** It sees what a player sees. It plans arcs, steered routes through gaps, lit shots through fire, and shots at ropes, loose rocks, weak supports and explosives. It waits for the moment: it plans each shot at several waits, and re-fires the best lever shots (ropes, kegs, rocks, switches) at every moment of the next 45 s, so a drop can be timed onto a walker. It fires until the mission ends or the quiver is empty. Reports solved or not, arrows used and stars. It uses standard arrows only, so it is a lower bound: an unsolved mission is not necessarily unsolvable. |
| `mech` | **Mechanism audit.** One at a time, every rope is cut, every loose rock dropped, every explosive set off, every weak support broken, every flammable lit and every switch thrown. Each is tried every 1.5 s over the first minute and compared with doing nothing. The report says what each one achieves: targets, objectives, captives freed, guards, boss wounds, civilians hurt, mission completed or failed. It also says whether the kills were credited to the shot. A mechanism that never does anything is either a red herring or broken. |
| `verify` | **Replays every recorded solution** (`tools/Playtest/solutions/<mission>.json`) from a fresh level, with the kit it was recorded with, then each optional's own run (`<mission>.opt1.json`, `.opt2.json`) where there is one. The stars are those a player can collect between them: optionals add up across wins (`Profile.CompleteMission`), so every star only has to be shown in some winning run. A level change that breaks the known way through, or an optional's run, shows up here. With `--strict` it exits 1 if any mission does not win or an optional's run no longer meets its optional. |
| `try <m> <file.json>` | Replays one candidate solution file and says which optionals it meets: the way to check a hand-written one before saving it in `solutions/`. |
| `robust <m>... [--file f.json]` | How forgiving each recorded shot is. Every shot in turn is loosed a little off (angle ±0.5/1/2°, draw ±0.03, wait −0.25/+0.25/+0.5 s, steering start ±0.15 s) with the rest as recorded, and the wins are counted. Aim for every shot to survive ±1° and ±0.25 s. |
| `settle <m>` | Wakes every loose piece, lets it come to rest and prints where it ends up and how it is turned, so the level can place it there. |
| `reach` | Plain-arrow reach against the distance to the farthest objective. |
| `fan` | Where plain shots land, angle by angle. |
| `shot <m> <ang> <draw>... [--wait s]` | Fire plain shots and print hits, moved pieces and the log. |
| `fly <m> <ang> <draw> <steerStart> x y ...` | Fire and steer through waypoints, printing the flight. It is a dry run: it lists the boosts and focus pickups it passes but does not apply them, so a route that relies on a boost flies differently under `try`. |
| `break <m> <x> <y>` | Destroy the piece nearest a point and watch what follows. |
| `pull <m> <label> [--at s] [--then s]` | Pull one mechanism from `mech` (any part of its label, e.g. `"rope r7"` or `Lever`) at time `--at`. Prints everyone's whereabouts every 0.5 s for 3 s, then after `--then` more seconds, then the log. |

## Flags

| Flag | Effect |
|---|---|
| `--report file.md` | Write the full Markdown report. |
| `--out dir` | Per-mission bot logs (default `playtest-out/`, git-ignored). |
| `--verbose` | Plans, shots and the event log. With `idle` it also prints the march log. |
| `--trace` | With `--verbose`: every hit, credit, damage, knockdown (with the line that caused it) and every turn a walker makes, with the reason (wall, prop, ledge). |
| `--strict` | Exit 1 if any mission misbehaves untouched or crashes (CI). |
| `--serial` | No child processes. |
| `--record` | With `play`: save each win to `solutions/`. It keeps whichever has more stars, then fewer arrows. A win at base stats is never replaced by one that needed the fair kit. |
| `--deep` | With `play`: plan from 12 candidates a shot instead of 6, at 11 waits, and sweep levers to 70 s in 1 s steps. About five times slower. |
| `--want 1\|2\|12` | With `play`: play for the mission's first and/or second optional as well as the win. Each optional counts like a kill up to what it asks, winning without it counts against the shot while arrows remain, an arrow limit caps the quiver, and the goals widen to suit (guards for *every hostile*, ropes for *cut ropes*, kegs for *chain reaction*, the relic, long shots for *distance*; kills by the world before arrows to the body for *environment kills*). With `--record`, a win that meets an optional the main solution misses is saved as `solutions/<mission>.opt<k>.json`. |
| `--kit fair` | With `play`: play with what a player who cleared every earlier mission could have bought (about 300 coins a mission plus boss bonuses, spent cheapest level first) and the previous era's bow. The default is `base`: no upgrades, the Old Yew. See `Kit.cs`. |

Watching a piece frame by frame is a debugging aid. Set `PT_WATCH=p18,p16` before `pull` to print
those pieces' positions, angles and velocities every 0.1 s. Add `PT_FINE=1` to print every
physics step instead.

## Reading the results

- *idle: … destroyed by itself* or *died before the player did anything*: a real bug. The level
  falls apart on its own.
- *disturbed: … moved 0.8 m once disturbed*: something settles when everything is woken at once.
  Under a metre this is usually harmless. Check it in the editor.
- *march route is blocked*, *stuck*, *shoved … by the march*: the route has a wall, a cliff or a
  prop on it. Walkers either stop for ever or bulldoze it.
- *N kill(s) NOT credited to the shot* (mech): the player did it, but the score will not say so.
  See `Core/Sim/Aftershocks.cs` and `Level.CreditLoad` for how credit travels.
- A mission the bot fails needs checking by hand with `fly`/`shot`/`pull`. Decide whether it is a
  level bug or a shot only a person would find. Write the shots as a solution file (the format
  `play --record` writes; set `"by": "hand"`), check it with `try`, and save it in `solutions/` so
  `verify` keeps it working. Each shot waits `wait` seconds of world time before it is loosed. After
  it lands, the sim waits for the level to calm down (up to 14 s), as the game does. A shot with
  `"skip": s` presses *Next arrow* after `s` seconds instead (the button does nothing before 0.6 s).
  You need this when a prop rides a moving barge or platform, because the level never calms and two
  timed shots would otherwise be 14 s apart.
- A mission's time limit counts, as in the game (`MissionSession.TickClock`). The clock runs from
  the first aim through every flight and aftermath, and a win that comes after it is *Out of time*.
- Every mission should be 3-star-able: `verify` should show 3★ for each. A missing star needs a
  win that meets that optional: try `play <m> --want <k> --record`, then by hand (the level's hint
  usually describes the trick), saved as `<mission>.opt<k>.json`. If it cannot be done, fix the
  level or the optional.

The latest results and what was fixed because of them are in `PLAYTEST_REPORT.md`.
