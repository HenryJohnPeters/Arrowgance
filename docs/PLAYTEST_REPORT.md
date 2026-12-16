# Playtest report

All 120 missions were played headless on Box2D, the physics engine Unity's Physics2D wraps. The
game's own Core rules were used throughout. See [PLAYTEST.md](PLAYTEST.md) for how to run it.
There are four passes:

- **idle** checks that each level holds together untouched and that every march route is
  walkable.
- **play** has an automated player try to win each mission at base stats with standard arrows.
- **mech** pulls every lever in every level, one at a time.
- **verify** replays a recorded winning shot script for every mission.

This file records the latest results, every bug the passes found and fixed, and what is still
open.

## Latest results

**Every mission has a recorded win.** `tools/Playtest/solutions/` holds one winning shot script
per mission, and CI replays all 120 (`verify all --strict`) on every push, so a level change
that breaks the way through fails the build.

| Check | Result |
|---|---|
| `verify all` | **120 / 120 win, 295 / 360 stars.** 99 at base stats (81 found by the bot, 18 by hand), 21 with the fair kit (20 by the bot, 1 by hand). |
| `idle all` | **0 missions misbehave untouched, 0 disturbed settles.** Every march in every mission walks its route. |
| `play all` (fresh, base stats) | 79 / 120 solved, 198 / 360 stars, 0 errors. The bot is greedy, so a fresh run is a lower bound; the recorded solutions are the proof. |
| `mech all` | 582 of 740 mechanisms do something. **No kill in any chain goes uncredited.** |
| `level.sh all validate` | 120 missions, 0 errors, 0 warnings. |
| `dotnet test tools/Tests` | 38 / 38 pass. |
| `tools/verify/Game.csproj` | Runtime builds against Unity 6000.3, 0 warnings. |

| Era | Recorded wins | Avg arrows | Stars |
|---|---|---|---|
| Medieval | 20/20 | 1.9 | 54/60 |
| Prehistoric | 20/20 | 2.7 | 46/60 |
| Roman | 20/20 | 2.4 | 51/60 |
| West | 20/20 | 2.2 | 47/60 |
| Sixties | 20/20 | 2.2 | 50/60 |
| Future | 20/20 | 2.9 | 47/60 |

**The fair kit.** A player reaches the late eras with upgrades, so the bot also plays with what a
player who cleared every earlier mission could have bought: about 300 coins a mission plus boss
bonuses, spent cheapest level first, and the previous era's bow (`tools/Playtest/Kit.cs`). The
21 missions that need it:

- prehistoric 07, 12, 13, 17, 18, 19
- medieval 19
- roman 14, 19, 20
- west 08, 16, 17
- sixties 14, 16
- future 03, 14, 15, 17, 19

future_19 is the only one shown to need it: two of its targets lie beyond any boost an
unboosted arrow can reach. The others are bot wins and may well fall at base stats to a person.

## Bugs found and fixed

### Levels that broke themselves (idle)

- **Towers with guards on them collapsed untouched.** Actor feet touched their ground, so
  kinematic actors shoved dynamic platforms down every step. Leg hitboxes now stop 4 cm short.
- **Cargo exploded when a train pulled away.** Impact damage used sliding speed; it now uses
  closing speed along the contact.
- Vehicles on the same rails crushed each other's riders. Kinematic bodies no longer damage
  each other.
- Movers now ease in and brake, and wake their cargo as they pull away.
- **Braziers and lamps lit their own walkways.** Loose flames now light things only once
  tipped or moved.
- Patrols bulldozed kegs and walked into live power cells. They now turn at props.
- Buttons on vehicles pressed themselves; only relative motion presses them now.
- Level fixes:
  - medieval_03: window pane buried in stone
  - medieval_07: cauldron lit the walkway
  - card-table heavy moved off the dynamite
  - flatcars given end stakes
  - rope bridges made into latched rigid decks
  - prehistoric_12 props fixed in place
  - prehistoric_20 firewood tied off uphill
  - wind zone raised above the ice wall

### Mechanisms that could never work

- **Every one-sided hinge was backwards.** The engine measures a hinge's angle from the piece
  to what it hangs on, which runs opposite to the piece's own rotation. `Limits(-95, 0)` on a
  left-hinged trapdoor therefore pinned it shut. This affected:
  - every `Trapdoor`
  - the sixties_20 lock-bridge leaves
  - the prehistoric slab
  - the medieval_20 powder gallery

  All are now symmetric, and `HingeRef.Limits` documents the trap.
- **Patrols treated a trapdoor's edge as a cliff** and turned back before reaching it
  (medieval_14: the boar never stepped on the pit). The ledge check now takes two probes 0.4 m
  apart, so a seam narrower than that is not a drop.
- **roman_01:** the lintel pinned the wedged column, so breaking the wedge did nothing. The
  portico was rebuilt: a roller over the wedge, one bay, a blind back wall, and the
  moneylender pacing beneath. It is now 1 arrow, 3★.
- **prehistoric_15 and roman_15:** the rope-bridge posts were solid blocks across the path, so
  the marchers stood at the bridgehead for ever and the "cut the bridge under them" plan could
  never happen. The posts are now backdrop.

### Walkers

- **Walkers fell through the 0.28 m gap at a rope bridge's end.** They now stand on both feet
  across a seam narrower than the body. One foot on something higher is a step, not a seam.
  The first version of this fix let a peasant "step up" into a stack of planks and crush them
  (medieval_13); the idle check caught it.
- **Marchers walked off cliffs and onto spikes.** With the bridge cut, prehistoric_15's envoy
  marched into the gorge, so cutting the vine at any moment was a 1-arrow win. In
  medieval_08, an early-dropped portcullis killed the whole party as they walked into its
  spikes. Marchers and freed captives now wait at a drop or a hazard, so the trap has to be
  timed.
- **Props on march routes:**
  - medieval_08: a crate on the road was pinched between two walkers and crushed a guard.
  - roman_19: the senator walked into his own crates.
  - sixties_17: a barrel was pushed 100 m along the quay.
  - future_07: power cells sat on the glass bridge.

  All were moved off the routes. future_07's cells now sit on brackets over the walkway, so they
  are still shootable.
- **west_15:** the party walked behind the powder coach. When it parked at the bridge they
  walked into its TNT and blew the bridge up themselves. The party now walks ahead of the
  coach.
- prehistoric_15's envoy started 88 m from the bridge (68 s of waiting). They now reach the
  spikes at about 8 s and the bridge at about 40 s.

### Scoring credit (mech)

The audit found kills the score never attributed to the shot. These cost the player chains,
multi-kills and the "environment kills" optionals. The following are now credited:

- loads on a broken support
- rope-borne loads and whole hinged bridges
- pieces knocked by a credited piece or a flung body
- riders thrown from a vehicle
- actors whose floor was destroyed
- anyone drowned or burnt in water or lava the player let loose

`Core/Sim/Aftershocks.cs` credits an otherwise unclaimed death within 6 s and 5 m of a
player-caused break, blast or cut.

### Balance

- Big animals were knocked over by small rocks. Knockdown impulse and tumbling ground now scale
  with body size.
- prehistoric_03's near rock hurts the mammoth but no longer kills it; the big boulder does.

### Closing what was still open

- **Riders.**
  - sixties_09: an alarmed rider paced along the roof of his moving car, walked off the front
    and was run over, which blew up the car. Riders now hold on.
  - roman_08: when two chariots passed in the same lane, the driver's footing switched to the
    other chariot, which carried him off. A rider now stands only on its own vehicle.
- **Credit.**
  - A loose piece keeps the shot's credit for 30 s (fixed pieces for 8 s), so a slow roll still
    counts.
  - Breaks and blasts with no cause fall back to a nearby aftershock.
  - A mover set going by a switch credits whatever it carries.
  - Whoever stands on ground the player set moving takes the credit (west_14's bear on the
    tipped bridge).
  - A lever that drops a trapdoor credits what rests on it.
  - The mech audit's 15 uncredited mechanisms are now 0.
- **Walkers stop at fire and lava** instead of walking in (prehistoric_10's fleeing caveman).
- **Settles.**
  - medieval_14's log pile and prehistoric_20's firewood now start where they come to rest.
  - The validator measured ball pairs by their bounding boxes and called touching balls on a
    slope overlapping. It now measures the circles.
- **Two levels could not be won as built.**
  - **medieval_16:** the trapdoor cage started asleep 2 cm above its leaf, so it never woke.
    Once woken by hand, it slid down a leaf that jammed against a 4 m cell floor and landed too
    slowly to burst. The cell is now 7 m deep and the cage sits flush on the leaf.
  - **future_13:** two regulator racks were metal with 12 hp. Metal takes a fifth of arrow
    damage, so the racks needed more hits than the quiver holds. They are now fragile, like the
    other racks in the era.
- **The bot.**
  - It times shots and levers.
  - It shoots through portals. Each planning probe used to put the real portal on cooldown, so
    every later probe ignored it.
  - It can play with the fair kit, and `--deep` searches harder.
  - 19 missions it could not crack were solved by hand with `try`. Each hand solution was
    checked against small changes in angle, draw and timing.

- **Fiddly hand solutions eased.** Six hand solutions won in the harness but were too tight for
  a thumb. `robust` now measures this: each shot is loosed a little off (angle ±0.5/1/2°, draw
  ±0.03, wait −0.25/+0.25/+0.5 s, steering start ±0.15 s) and the wins are counted. The levels
  were changed until every nudge wins:

  | Mission | Before | After | Change |
  |---|---|---|---|
  | prehistoric_14 | 27/35 (last shot 3/11) | 36/36 | The gas pod sits between the two stalactites, so one pop drops both; the timber is 2 m lower; a focus pickup at the foot of the climb. |
  | prehistoric_08 | 21/26 (second shot 9/13) | 26/26 | The spearman turns under the cage (drop window 0.8 s → 1.7 s) and always hears the first crash; a longer vine on the ice block; a taller clear-ice window. |
  | sixties_18 | 35/38 (first shot 9/12) | 38/38 | A focus pickup just inside the fuel hatch. |
  | future_13 | 26/39 | 39/39 | A lower deflector, a slower laser blink, a lower garden block, a shorter drone patrol and a third focus pickup. |
| sixties_13 | 27/35 (first shot 3/11) | 37/37 | The look-out stands 4 m behind the pigeon loft instead of 1.4 m, so a lob over the loft can be steered down onto him; flat shots still hit the loft. |
| west_18 | 9/13 | 13/13 | The four glass relays are 1.6 m tall instead of 1 m; a focus pickup moves behind relay 3 and a new one sits on the run-in to relay 4. |

## Still open

Nothing found by the playtest is left unfixed. What a headless harness cannot settle:

- **Physics feel in the editor.** The harness uses Box2D directly. Its settings match the
  runtime's (60 Hz fixed step, 8 velocity and 4 position iterations, the same gravity,
  continuous collision on heavy and round bodies, bodies that start asleep), but Unity's Box2D
  build and interpolation are not bit-identical. Confirm these in the editor:
  - rope bridges under load
  - catapult releases
  - ragdolls on moving vehicles
- **Other hand solutions a little tight.** `robust` on the other 13 hand solutions: four win
  every nudge (roman_13, future_18, future_19 and medieval_15 bar a late steer). These lose a
  nudge inside ±1°, ±0.03 draw or ±0.25 s; worth watching in real play:
  - medieval_12 shot 1 and medieval_16 shot 1: −1°.
  - medieval_18 shot 3: −0.5° (and ±2°).
  - prehistoric_16 shot 1: ±0.03 draw.
  - sixties_08 shot 2: +0.5° and +1°.
  - future_09: shot 1 waiting 0.25 s longer, shot 2 at −0.03 draw.

  Only a late or early steer (±0.15 s) or ±2° beats prehistoric_06, roman_17 and sixties_15.
  Bot solutions were not tuned for this; they show only that a line exists, and a player will
  find their own.
- **Harness limits worth knowing.**
  - Between shots the harness waits until the world is calm (up to 14 s); a player can shoot
    sooner.
  - `fly` is a dry run that ignores pickups (see PLAYTEST.md).
  - The bot's route-following wastes focus on long multi-turn routes, which is why hand
    solutions were needed.
