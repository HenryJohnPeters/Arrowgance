# Playtest report

All 120 missions were played headless on Box2D, the physics engine Unity's Physics2D wraps. The
game's own Core rules were used throughout. See [PLAYTEST.md](PLAYTEST.md) for how to run it.
There are three passes:

- **idle** checks that each level holds together untouched and that every march route is
  walkable.
- **play** has an automated player try to win each mission at base stats with standard arrows.
- **mech** pulls every lever in every level, one at a time.

This file records the latest results, every bug the passes found and fixed, and what is still
open.

## Latest results

| Check | Result |
|---|---|
| `idle all` | **0 missions misbehave untouched.** 2 sub-metre settles when every body is woken at once: the medieval_14 log pile (0.7–0.9 m against its stake) and the prehistoric_20 firewood (0.8 m). Both are harmless; check them in the editor. Every march in every mission walks its route. |
| `play all` | **66 / 120 solved, 161 / 360 stars**, 0 errors, in 1.8 min. |
| `mech all` | **584 of 740 mechanisms do something** (ropes, loose rocks, explosives, weak supports, flammables, switches). That is up from 526 before the fixes below. Every mission has at least one working mechanism except medieval_01, the tutorial, whose two crates are only props. |
| `level.sh all validate` | 120 missions, 0 errors, 0 warnings. |
| `dotnet test tools/Tests` | 37 / 37 pass. |
| `tools/verify/Game.csproj` | Runtime builds against Unity 6000.3, 0 warnings. |

| Era | Solved by the bot | Avg arrows | Stars |
|---|---|---|---|
| Medieval | 12/20 | 1.5 | 31/60 |
| Prehistoric | 9/20 | 1.9 | 21/60 |
| Roman | 15/20 | 2.3 | 38/60 |
| West | 13/20 | 2.3 | 30/60 |
| Sixties | 11/20 | 1.9 | 24/60 |
| Future | 6/20 | 2.3 | 17/60 |

Over the playtest the bot went from 48 to 51, 65 and then 66 solved. Part of that is a better
bot; part is levels that were broken and are now fixed.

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

## Still open

### Kills not credited in long chains (15 mechanisms in 8 missions)

| Mission | Mechanisms with an uncredited kill |
|---|---|
| west_08 | rope r19, both boulders, the beam |
| sixties_09 | the car and two oil drums |
| prehistoric_10 | the hide tent (fire spread), a stalactite |
| roman_08 | the burning chariot, an oil amphora |
| prehistoric_06 | rope r7 |
| roman_15 | the stone block in the cutting |
| west_14 | a TNT barrel |
| future_18 | a button's chain |

In each, the chain passes through a piece that topples with no recorded cause, or the death
comes more than 6 s later (slow fire spread). The mission still completes; only score
attribution is affected. Fixing these needs a cause on contact for every dynamic piece, which
is a bigger change than the bug.

### Missions the bot did not solve

The bot is a lower bound: it plays at base stats, with standard arrows, without upgrades, and
does not time levers against moving targets.

**Provably winnable.** For 9 of the 54 unsolved missions, the mech audit shows a single
mechanism that completes the mission by itself: future_02, future_05, future_17, medieval_17,
prehistoric_16, sixties_10, west_08, west_12, west_20. The bot did not find the shot.

**Checked by hand:**

- **medieval_14:** the bot hits the pit lever when the boar isn't on the trapdoor. Pulled at
  8.5 s, the lever drops the boar onto the spikes.
- **medieval_17:** in the previous run the bot solved it in 3 arrows. This run it timed shot 3
  differently and hit the knight's armour. This is bot variance, not a level change.
- **prehistoric_05:** the smoke-hole shot needs two 90° turns in one flight. That is an expert
  shot.

**Needs a person.** The remaining unsolved missions need a person with the editor:

| Era | Missions |
|---|---|
| Medieval | 12, 15, 16, 18, 19, 20 |
| Prehistoric | 06, 07, 08, 12, 13, 14, 17, 18, 19, 20 |
| Roman | 13, 14, 17, 19, 20 |
| West | 11, 16, 17, 18 |
| Sixties | 08, 13, 14, 15, 16, 18, 19, 20 |
| Future | 03, 04, 09, 10, 11, 13, 14, 15, 18, 19, 20 |

Most are late-era missions built around steering through tight gaps, multi-stage objectives
or bosses with several phases. The mech audit shows their mechanisms work (bosses take about
a third of their health per big drop). It cannot show whether a person can thread the
required shots. Expect these to be the hardest in the campaign, and tune them from real play
data.

### Simulation fidelity

The harness uses Box2D directly, not Unity. Solver iterations, contact offsets and
interpolation differ slightly, so confirm in the editor:

- rope bridges under load
- catapult releases
- ragdolls on moving vehicles
- the two sub-metre settles listed above
