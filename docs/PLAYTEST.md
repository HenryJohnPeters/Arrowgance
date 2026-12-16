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
| `play` | **The bot plays every mission.** It sees what a player sees. It plans arcs, steered routes through gaps, lit shots through fire, and shots at ropes, loose rocks, weak supports and explosives. It fires until the mission ends or the quiver is empty. Reports solved or not, arrows used and stars. The bot plays at base stats with standard arrows, so it is a lower bound: an unsolved mission is not necessarily unsolvable. |
| `mech` | **Mechanism audit.** One at a time, every rope is cut, every loose rock dropped, every explosive set off, every weak support broken, every flammable lit and every switch thrown. Each is tried every 1.5 s over the first minute and compared with doing nothing. The report says what each one achieves: targets, objectives, captives freed, guards, boss wounds, civilians hurt, mission completed or failed. It also says whether the kills were credited to the shot. A mechanism that never does anything is either a red herring or broken. |
| `reach` | Plain-arrow reach against the distance to the farthest objective. |
| `fan` | Where plain shots land, angle by angle. |
| `shot <m> <ang> <draw>... [--wait s]` | Fire plain shots and print hits, moved pieces and the log. |
| `fly <m> <ang> <draw> <steerStart> x y ...` | Fire and steer through waypoints, printing the flight. |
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
  level bug or a shot only a person would find.

The latest results and what was fixed because of them are in `PLAYTEST_REPORT.md`.
