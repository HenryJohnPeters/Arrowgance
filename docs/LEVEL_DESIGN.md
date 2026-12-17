# Level design guide

Missions are C# data, written with `MissionBuilder` (`Assets/ArrowDynamics/Core/Dsl`). This page is
the contract between level data and the runtime: what every element does once the game is running,
how to place things, and what a finished mission must contain.

Read alongside:

* `Core/Dsl/MissionBuilder.cs` and `Core/Dsl/SetPieces.cs` — the authoring API (XML docs on every call).
* `Core/Data/PropCatalog.cs`, `Core/Data/ActorCatalog.cs` — every prop, decor sprite and character.
* `Content/Eras/MedievalOnboarding.cs` — three complete, validated missions to copy from.

## Tooling

```
tools/level.sh <Era|all> validate          # errors must be zero; read the warnings
tools/level.sh <Era> render <dir> [n]      # SVG blueprint per mission (n = one mission index)
node tools/svg2png.cjs <dir>/<id>.svg      # PNG of a blueprint, for eyeballing
tools/level.sh all catalog                 # props / decor / actors with sizes and notes
tools/level.sh <Era> stats                 # one line per mission
tools/level.sh <Era> shots                 # which objectives a plain (unsteered) arc can reach
```

`shots` fires a fan of base-stat arrows at every angle and draw against the terrain. Early missions
should have most objectives reachable by a plain arc. Later ones should depend more on steering
and indirect routes, and the per-era percentage it prints is a quick way to check the curve.

Era names: `Medieval Prehistoric Roman West Sixties Future Egypt`. With an era name only that era's
files are compiled, so eras can be worked on independently.

The blueprint shows terrain, pieces (white outline = dynamic, black = static, yellow = kinematic,
red = explosive, magenta = objective), ropes, hinges (green free / red latched), zones, switch
wiring, actors (red target, orange guard, green civilian, blue hostage, magenta boss), pickups and
two reference arcs from the archer (20° and 45° at base full draw, unsteered).

## Coordinates and scale

* Metres. `+x` right, `+y` up. `(0,0)` is the bottom-left of the level; `Size(w, h)` is the playable frame.
* The archer stands on the left and shoots right. A person is 1.8 m tall and 0.7 m wide.
* The camera shows roughly 32 × 18 m at rest and zooms out to about 60 × 34 m at speed.
* **Pieces are placed by bottom-centre**, actors by their feet, terrain blocks and zones by two corners.
* Door and archway openings: at least 2.6 m high. Gaps an arrow is expected to fly through: at
  least 1.5 m. Tunnels meant to be steered through: at least 3 m wide with bends no tighter than
  a 4 m radius.

## The arrow

* Launches from about `(archer.x + 0.5, archer.y + 1.4)`. Base full draw is 34 m/s; gravity 13.5 m/s².
  Unsteered, a 45° shot carries roughly 80–90 m on flat ground.
* Steering only works while the player holds to focus (slow motion, 0.2× time). In focus the arrow
  turns hard (a U-turn in about 3 m) but turning bleeds speed and focus is limited: about 4.8 s of
  real time at base, regenerating slowly in normal flight. A base-stats player can make roughly
  three U-turns or six right-angle turns per full bar.
* Climbing costs speed, diving regains it. Below ~7 m/s the arrow can barely be steered.
* One arrow at a time. The mission's `Quiver(n)` is the base issue; upgrades add up to +4 (and a
  bow may add 1–2).

### What arrows do to materials

| Material | Square-on hit | Glancing hit (angle from surface) |
|---|---|---|
| Dirt | sticks | sticks |
| Wood | sticks; passes through thin wood (planks ≤ 0.3 m) when fast | ricochets under ~11° |
| Stone | stops | ricochets under ~36° |
| Metal | stops | ricochets under ~46° |
| Crystal (`mirror_panel`) | always ricochets, keeps 97% speed | always ricochets |
| Ice, Bone | sticks / may pass through thin pieces | ricochets under ~30° / ~22° |
| Glass, anything `Fragile` | shatters; arrow continues at 93% speed | same |
| Cloth, Flesh | passes through or sticks | same |

Terrain can never be passed through. A ricochet keeps roughly 60–85% of speed.

### What arrows do to people

* Ordinary characters (hp 10–12) drop to one reasonable arrow anywhere; head hits count triple.
* `helmet` → head hits glance off at base stats. `armour` → torso hits glance off at base stats.
  Limbs are never armoured (0.8× damage). A base-stats player cannot simply shoot a knight
  (helmet + armour, hp 20) in the chest: design something to drop, blow up, burn or collapse.
* A fast base arrow goes through one unarmoured person and sticks in the next: two in a line is a
  fair "multi-kill" ask at base stats; three or more needs the environment (or upgrades later on).
* `.Shield()` actors hold a metal shield towards the archer. Frontal hits to head and torso are
  blocked; come from above or behind, or use the scenery.

## Ways things die (design these on purpose)

* **Crush.** A falling or flying body hurts in proportion to speed and mass. Anything from the
  catalogue marked `Heavy` (chandelier, bell, boulder, safe, piano, stone blocks…) dropped 2 m or
  more kills ordinary characters; dropped 4 m or more it kills armoured ones and badly hurts bosses.
* **Blast.** Explosives kill ordinary characters within about 60% of their blast radius and hurt
  to the edge. Blasts set off other explosives, ignite flammables, cut ropes, shatter fragile
  pieces, shove everything else and shake `Precarious` pieces loose within 1.5× the radius (those
  drop from where they hung, so they land on whoever is underneath).
* **Fire.** `Flammable` pieces burn down over a few seconds and spread to flammables within about
  1.2 m. Characters touching flame panic and are out after a second. Ropes tied to burning pieces
  burn through. Water puts fire out.
* **Falls.** When what a character stands on goes away they fall. About 5 m kills an ordinary
  character, 7.5 m an armoured one, 10 m a brute.
* **Hazards.** `Hazard` pieces (spikes, weapon racks, cactus) kill on contact when someone is
  thrown or dropped onto them, however short the drop.
* **Zones.** Lava, active lasers, electricity: lethal. Deep water (≥ 1.5 m) removes anyone who
  falls in.
* **Death blasts.** `west_bomber`, `fut_drone`, `fut_mech`, `fut_overseer` explode when they go.

Behaviours designs may rely on:

* Any arrow hit on an explosive piece sets it off (unless the piece is frozen).
* A blast sets off explosives and loosens precarious pieces up to 1.5× its radius. Solid ground
  between them reduces damage and shove, but it does not stop a chain reaction.
* A blast triggers any lever, button, gong or tripwire within its radius.
* Walking characters push loose pieces in their way, and they only turn round at terrain or a
  ledge. Keep patrol ranges clear of props that hold something up.
* Use `ZoneById(id)` to get at a zone made earlier, such as a portal's exit (`entry.def.link`).

Kills that the arrow did not deliver in person score as environmental, and each hand-off adds a
link (arrow → rope → chandelier → knight is a 2-link chain; add a keg the chandelier lands on and
the guard that flattens and it is 4). `ChainReaction(n)` optionals count links.

## Elements

### Terrain
`Ground`, `Ceiling`, `Solid`, `Block`, `Platform`, `Wall`, `Building`. Static, indestructible.
`Backdrop` paints a non-solid polygon (interiors). `Ground(...)` must run left to right and should
extend past both ends of the level (start at x = -10, end at width + 10).

### Pieces
`Prop(skin, x, baseY)` uses catalogue size, material, hit points and flags. `Box`/`Ball`/`Poly`
make plain shapes (dynamic unless `.Static()`). Useful modifiers: `.Static()`, `.Hp(n)`,
`.Unbreakable()`, `.Rot(deg)`, `.Flammable()`, `.Explosive(radius)`, `.Fragile()`, `.Heavy()`,
`.Hazard()`, `.Precarious()`, `.Objective()`, `.Protected()`, `.Layer(-1|0|1)`, `.Id("name")`.

* Dynamic pieces start asleep exactly where they are placed and stay put until something disturbs
  them: a hit, a blast, a support giving way, someone walking into them. Rest them on something
  (the validator warns about pieces with nothing under them). Keep stacks to six or fewer.
* `Precarious` pieces hang in place (static) until hit by an arrow or shaken by a blast, then fall
  straight down from where they hung.
* `Objective` pieces must be destroyed (give them hit points). `Protected` pieces must survive.
* `Igniter` pieces (torch, campfire, brazier, chandelier, oil lamp): an arrow flying through the
  flame becomes a fire arrow for the rest of its flight. This is how fire reaches a player who
  has only standard arrows: put a torch on the way.

### Ropes and chains
`Rope(x, y, piece)`, `Hang(skin, x, anchorY, drop)`, `Hang2(...)`, `HangBox(...)`. Any arrow that
crosses a rope cuts it. `.Chain()` makes it metal: only piercing/explosive arrows, blasts or a very
fast square hit sever it, so use chains where the cut should be earned (and offer another way).
Ropes burn. Maximum length 45 m.

### Hinges
`Hinge(piece, x, y)` pins a piece to the world; `Hinge(a, b, x, y)` joins two pieces.
`.Limits(min, max)`, `.Motor(deg/s)`, `.Latched()` (rigid until a `Release`), `.Breakable()`.
Set pieces built on these: `Trapdoor`, `Drawbridge`, `Seesaw`, `Catapult`, `RopeBridge`.

### Movers
`piece.Path(speed, LoopMode, x1, y1, …)` turns a piece kinematic and sends it along world points
(piece centres). `.Stopped()` waits for a `Start`. Actors and pieces declared `.On(mover)` ride
along. Trains, chariots, hover pads, flying cars and lifts are all movers.

### Zones (two corners)
| Call | Effect |
|---|---|
| `Wind(x0,y0,x1,y1, fx, fy)` | Accelerates arrows and light debris. 6 is a breeze, 14 is a gale, 25 a jet. Use `fy > 0` for updrafts. |
| `Water(…, current)` | Stops arrows within a few metres, floats wood, puts out fire, removes anyone who falls in where it is ≥ 1.5 m deep. |
| `Lava(…)` | Kills, burns arrows, ignites flammables. |
| `Laser(…)` / `LaserGate(x, y0, y1, on, off, phase)` | While on: destroys arrows, kills actors. `.Blink(on, off, phase)` or wire to a switch. |
| `Barrier(…)` | While on: solid to arrows only. |
| `Electric(…)` | While on: kills actors inside; arrows passing through carry a charge to their next hit. |
| `Fire(…)` | Ignites arrows and flammables. |
| `Gravity(…, scale)` | Multiplies gravity inside for arrows and bodies (0.2 floaty, 0 weightless, negative inverted). |
| `Tar(…)` | Arrows stop dead; actors cannot walk through. |
| `Conveyor(…, speed)` | Carries bodies and walking actors along x. |
| `Portal(ax, ay, bx, by)` | Linked pair; arrows entering one leave the other with the same velocity. |

Any zone can start `.Off()` and be switched with `Enable` / `Disable` / `Toggle`.

Zones act on loose props whose centre is inside, and only once they are moving: a barrel placed
in water or at the edge of a wind stays where you put it until something disturbs it. Movers
(barges, lifts, trains) keep their course through zones, and water does not put out a burning boat.

### Switches and wiring
`Lever` (arrow hit), `Button` (arrow or bump), `Gong` (arrow), `Plate` (weight lands on it),
`Tripwire` (anything passes). Chain actions with `.Does(target, verb, delay)`:

| Verb | On a piece | On a rope / hinge | On a zone | On an actor |
|---|---|---|---|---|
| `Break` | destroys it | cuts / snaps it | – | – |
| `Release` | cage: frees occupants. Precarious: drops it | rope: cuts. latched hinge: unlatches | – | – |
| `Detonate`, `Ignite` | explosive goes off / catches fire | – | – | – |
| `Start`, `Stop`, `Toggle` | mover | – | – | – |
| `Enable`, `Disable`, `Toggle` | – | – | on / off | – |
| `Alert` | – | – | – | wakes / panics them |

Switches fire once unless `.Repeatable()`. `.Objective()` makes pulling it a mission requirement.

### Actors
`Target` (must go), `Guard` (hostile, optional), `Civilian` (do not harm), `Hostage`/`Captive(kind, cage)`
(must be freed and survive), `Boss` (boss missions only). Behaviours: default idle, `.Patrol(minX, maxX)`,
`.Sleep()`, `.Sit()`, `.Sentry()`, `.Busy()`, `.March(exitX, delay, speed)`.

* A marching `Target` that reaches `exitX` has escaped: mission failed. Marchers break into a run
  once alarmed, so the first shot matters.
* Anyone within about 12 m of a death or explosion is alarmed: patrols speed up, idlers scurry
  about their platform. Sleepers stay asleep unless something lands within 4 m.
* A `Captive` is freed when its cage breaks (drop it 3 m or more, or blow it up nearby) or
  receives `Release`. Occupants survive the fall. Free-standing `Hostage`s (no cage) are freed
  when every `Target` is down. Hostages die like anyone else: mind your blast radii.
* Four-legged kinds (boar, mammoth, sabre-tooth, lion, bear, dog, K-9000) take several arrows;
  head hits triple. They patrol at speed and are best met with something heavy.
* `fut_drone` flies: place it in mid-air and give it `.Patrol(minX, maxX)`.
* Bosses have a health bar and `.Phase(fraction, taunt, Act.Do(target, verb, delay)…)` hooks, fired
  once each as health falls. Bosses are armoured: plan two or three environmental "big hits" plus
  a way to finish with arrows, and use phases to change the arena (open a lava sluice, start a
  mover, switch on lasers, drop reinforcements' platform).

### Pickups
`Focus` (+50% focus bar), `Boost` (+12 m/s), `Coin`/`Coins(line)`, `Relic` (exactly one, hidden:
behind a breakable, down a side tunnel, above the obvious route, somewhere a curious arrow goes).
Collected by flying the arrow through them. Lay focus and boost pickups along any route that asks
for more than one bar of steering.

### Scenery
`Decor(skin, x, baseY, scale, layer)` and `Wildlife(kind, x, y, count)`. Purely visual. Dress
every mission: at least six decor items and some wildlife from the era's list.

Scenery must sit somewhere believable (`Core/Validation/DecorRules.cs`):

* **Wall-mounted** pieces need a wall, backdrop or fixed structure fully behind them: `banner`,
  `laurel_banner`, `castle_window`, `stained_glass`, `shield_wall`, `cave_painting`, `mosaic`,
  `wanted_poster`, `light_strip`, `monitor_wall`. Banners, strip lights and screens may instead
  hang from a ceiling or ledge. A piece on a rock face must be on layer −1 or above, so it draws
  in front of the rock.
* **Everything else** stands on something: its base within 0.6 m of the ground or a platform,
  and not buried. `warning_holo` is a projection and may float.

`Build()` snaps scenery into place as a level editor would:
* free-standing pieces drop onto the surface below;
* buried pieces are lifted out;
* wall pieces move to the nearest wall within 12 m;
* anything else is removed.

`tools/level.sh all decor` lists what was moved in the authored data. Place scenery
deliberately rather than relying on the settle pass.

## What every mission must have

1. `Summary` (≤ 120 chars), 2–3 `Brief` lines, exactly 1 `Outro` line, a `Hint` (≤ 140 chars).
   Every dialogue line is ≤ 140 chars.
2. `Size`, `Archer`, `Quiver` (usually 3–5), `Time`, optionally `Weather`, `Wind`, `TimeLimit`.
3. A primary objective that matches its `MissionType` (the validator enforces this).
4. Exactly two `Optional` objectives of different kinds, both achievable in the level as built.
5. Exactly one `Relic`.
6. **At least two genuinely different solutions**, one of which works with standard arrows and
   no upgrades. Later eras may assume the player is competent, never that they have bought anything.
7. A reason to steer: something the unsteered arc cannot reach.
8. Zero validator errors. Look at the blueprint PNG and check it reads the way you intended.

Robustness matters more than cleverness: the physics will not behave identically on every device.
The primary solution should be something sturdy (cut a rope over a target, hit a keg, drop a
rock). Save the five-step contraptions for optional objectives and second solutions.

## Difficulty across an era

| Missions | Width | Notes |
|---|---|---|
| 1–5 | 90–140 m | One idea per mission. Introduce the era's signature mechanic. |
| 6–12 | 130–200 m | Combine two mechanics. Moving parts. First real steering challenges. |
| 13–19 | 180–320 m | Long flights, interiors, caves, timing, multiple objectives. |
| 20 | 160–260 m | Boss arena. Phases that change the room. |

Every era needs each mission type at least once: Assassination, Rescue, Ambush, Siege, Hunt,
Sabotage, Boss (mission 20). A good spread is 5 / 3 / 2 / 3 / 2 / 4 / 1.

## Writing

The hero is a medieval mercenary, unnamed, tired, professional, and dragged through history by a
bow he does not understand. He says little, and what he says is practical: what he can see and
what he will shoot. He is never surprised for long and never tells jokes. Clients are distinct and
slightly awful, but they talk like adults with a job to hand out, not like comedians.

The player wants to get to the shooting. A briefing is the job and the one thing worth noticing;
an outro is the result. Most lines should carry no joke at all. Dry wit is allowed when it is rare.

* Speakers: `"hero"`, `"client"`, `"narrator"`, or a character's name for one-off voices.
* Short lines. One idea each. No exclamation marks from the hero.
* No catchphrases or running gags repeated mission after mission. No all-caps speech, no pidgin,
  no punchline in every outro.
* Barks are what a guard would actually shout when alarmed ("Archer! Up there!"). They live in
  `ActorCatalog`; do not add per-mission `.Bark()` lines.
* No pop-culture quotes, no memes, no "random" humour, no fourth-wall breaks, no toilet jokes.
* No real people, no film or television characters, no modern brand names.
* Light storytelling: a thread through the era is welcome (a rival, a running complaint, a client
  who gets steadily more nervous), lore dumps are not.
* British spelling.
