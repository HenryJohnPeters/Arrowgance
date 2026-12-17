# Art pipeline

All art is authored as code: Node scripts in `tools/art/` build SVG and rasterise it to PNG with
headless Chromium (`tools/art/lib.cjs`). Nothing is hand-painted, so every sprite can be
regenerated, re-themed or re-sized from source, and a new era is a new generator script.

```
node tools/art/gen_exemplar.cjs [sheet.png]   # the three style exemplars
node tools/art/gen_<group>.cjs [sheet.png]    # each group writes PNGs + an optional contact sheet
```

Adding one era should not re-render (and risk changing) everybody else's files, so the
generators take a filter: `gen_props.cjs --only a,b` and `gen_decor.cjs --only a,b` (skins),
`gen_backgrounds.cjs <era>` and `gen_tiles.cjs <era>` (one era's set; the tile run then skips the
shared materials), `gen_actors.cjs --ids=a,b` (actor ids, bow ids, arrow types, wildlife kinds) and
`gen_ui.cjs --names a,b` (UI file names). `gen_props`/`gen_decor --check` and the `gen_ui` contract
report still cover the whole catalogue.

Output goes to `Assets/ArrowDynamics/Resources/Art/<Folder>/<name>.png`. The runtime loads by
name, packs each era's sprites into an atlas at load time and builds sprites with the pivots
described here, so **file names, canvas sizes and anchor points on this page are a contract**.

## House style

* **Scale:** 100 px = 1 m. A prop's canvas is exactly its collider size × 100 (a 0.9 × 1.2 m
  barrel is 90 × 120 px). Keep a 2–3 px safe margin so outlines are not clipped.
* **Outline:** everything has one, colour `#2a1b12`, 3 px, round joins (`lib.paint(fill)`).
  2.5 px on tiny items, 4 px on shapes over 300 px.
* **Light from the top-left.** Flat base colour, one darker shade shape low/right (about 20–25%
  darker, partial opacity), one small soft highlight top/left. No gradients on solid objects;
  gradients are for glass, glows, liquids and skies only.
* **Detail** is a few confident 2 px strokes in the shade colour (grain, cracks, folds, rivets),
  never noise. Slightly irregular shapes (`lib.wobble`) beat ruler-straight ones.
* **Palette:** storybook, slightly desaturated; `lib.PAL` for materials, `lib.ERA[era]` for each
  era's accents. Each era should be recognisable from its props alone: warm timber and heraldic
  blue/red (medieval); bone, hide, lava orange (prehistoric); marble, terracotta, imperial red
  (roman); sun-bleached wood, rust, denim blue (west); neon pink/teal on charcoal (sixties); dark
  steel with cyan/magenta glow (future); sandstone, mudbrick and palm green with Nile blue-green,
  lapis `#3B5BD6` and gold leaf (egypt).
* **Characters:** large heads, dot eyes, a brow line for attitude, no mouths unless it helps.
  No gore, ever: defeat is slapstick.
* Deterministic: seed any randomness (`lib.rng('name')`) so re-runs are byte-stable.

## Folders and specs

### `Props/<skin>.png` — physics props
One PNG per entry in `PropCatalog` (run `tools/level.sh all catalog`). Canvas = size × 100 px;
circles are a (2r × 100)² square with the disc filling it. Drawn upright, as it rests.
Extra prop-folder sprites used by switches: `sw_lever_base` (80×40), `sw_lever_arm` (24×90, pivot
at bottom centre), `sw_button` (50×50), `sw_plate` (160×24), `sw_gong` (110×130), `sw_tripwire`
(30×200, two posts and a cord).

### `Decor/<skin>.png` — scenery
One PNG per decor entry in `PropCatalog`. Canvas = size × 100 px, base of the object on the
bottom edge.

### `Tiles/` — seamless fills (tile in both axes unless noted)
* `wood, stone, metal, glass, dirt, cloth, ice, bone, crystal` — 256×256 material fills for plain
  boxes. Low contrast: they sit behind outlines drawn by the runtime.
* `terrain_<era>` — 256×256 ground body for each era; `rock_<era>` — 256×256 stone/structure
  body for each era (castle masonry, cave rock, marble, adobe/mine rock, brick/concrete, steel plate,
  limestone/sandstone ashlar).
* `terrain_<era>_top` — 256×64 surface strip (grass, scrub, sand, kerb, deck plate, drifted sand
  with dry tufts), tiles in x
  only, sits on top of the ground body with its top edge at the walkable surface.

### `Backgrounds/` — parallax
`<era>_far`, `<era>_mid`, `<era>_near`: 2048×768, seamless in x, transparent sky, silhouettes
rising from the bottom edge (far: horizon to ~35% height, pale and hazy; mid: ~50%; near: ~40%,
darkest and most detailed). The sky gradient, sun/moon, clouds and time-of-day tint are drawn by
the runtime from `EraDef` colours, so do not bake a sky in.

### `Actors/<id>.png` — character sheets
All characters face **right**, limbs hanging straight down, drawn in fixed cells so the runtime
can cut and rig them without metadata. Coordinates are pixels from the sheet's top-left.

**Humanoid sheet, 512×256** (drawn for a 1.8 m person; the runtime scales by `ActorInfo.scale`):

| Part | Cell (x, y, w, h) | Anchors inside the cell |
|---|---|---|
| Head | 0, 0, 192, 192 | neck pivot (96, 150); skull centred about (98, 124), radius ≈ 26; hats, plumes and horns may fill the space above |
| Torso | 192, 0, 128, 128 | neck (64, 30); shoulder (64, 38); hip (64, 82); coat tails may hang to y ≈ 110 |
| Upper arm | 320, 0, 64, 64 | shoulder (32, 14) → elbow (32, 44) |
| Lower arm + hand | 384, 0, 64, 64 | elbow (32, 12) → hand (32, 42) |
| Upper leg | 320, 64, 64, 64 | hip (32, 12) → knee (32, 50) |
| Lower leg + foot | 384, 64, 64, 64 | knee (22, 10) → ankle (22, 40); sole at y = 50; toe points right |
| Shield (optional) | 448, 0, 64, 128 | centre (32, 64) |
| Held item (optional) | 192, 128, 256, 64 | grip (40, 32); item points right |

Give limbs rounded ends so joints overlap cleanly at any angle. The same arm and leg art is used
for both sides (the far side is tinted darker at runtime). Leave unused cells transparent.

**Quadruped sheet, 512×256:**

| Part | Cell | Anchors |
|---|---|---|
| Body | 0, 0, 288, 160 | neck (236, 60); front hip (214, 112); rear hip (66, 112); tail root (30, 58) |
| Head | 288, 0, 160, 128 | neck pivot (36, 70); tusks/horns/manes welcome |
| Front leg | 448, 0, 64, 128 | hip (32, 14) → sole (32, 118) |
| Rear leg | 448, 128, 64, 128 | hip (32, 14) → sole (32, 118) |
| Tail | 288, 128, 128, 64 | root (112, 32), extending left |

**Single sheet, 256×128:** one centred sprite (drones).

Sheets needed: every id in `ActorCatalog` except `hero`, plus one hero sheet per outfit in
`Balance.Outfits`: `hero_leathers, hero_forester, hero_herald, hero_blackguard, hero_motley,
hero_relic_hunter, hero_plague, hero_champion`. The hero is always recognisably medieval, hooded,
and his held-item cell stays empty (the bow is separate).

### `Gear/`
* `bow_<id>.png` for each bow in `Balance.Bows` — 64×192, drawn vertical with the belly bulging
  right, grip centre at (36, 96), limb tips at (16, 8) and (16, 184). Do not draw the string.
* `arrow_<type>.png` for each arrow type id (`standard, fire, split, pierce, explosive, frost,
  shock`) — 128×32, shaft along y = 16, tip at x = 124, nock at x = 6.

### `Wildlife/<kind>.png`
128×64: two 64×64 animation frames side by side (wings up/down, hop/land), facing right. Kinds:
`crow, rabbit, chicken, pterosaur, dragonfly, lizard, dove, goat, seagull, vulture, armadillo,
rattlesnake, pigeon, alley_cat, rat, mini_drone, cleaner_bot, robo_pigeon, ibis, scarab,
desert_cat`. Ground critters (everything not flown by the runtime: `ibis`, `scarab` and
`desert_cat` included) stand on (32, 60) in each frame; frame 0 is idle, frame 1 is moving.

### `Fx/` — particles and effects (white or naturally coloured, tinted at runtime)
`dot` (64, soft round), `spark` (64×16 streak), `smoke` (128 puff), `splinter` (48×16), `shard`
(40×40 glass triangle), `chunk` (40×40 stone), `leaf` (32), `feather` (48×20), `ember` (24),
`star` (64, five-point), `ring` (256 thin shockwave), `glow` (256 radial falloff), `flame` (192×96:
three 64×96 frames), `cloud_1`, `cloud_2` (512×192), `rain` (8×64), `snow` (16), `ash` (16),
`vignette` (512×512, transparent centre, dark edges), `portal` (256 swirl), `laser` (32×32,
tiles in y), `rope` (64×16, tiles in x, runs along x), `chain` (64×16, tiles in x), `water_top` (256×32, tiles
in x), `lava_top` (256×32, tiles in x), `bolt` (128×32 lightning segment), `frost` (128 crystal
burst), `trail` (128×16 soft streak), `pickup_focus`, `pickup_coin`, `pickup_relic`,
`pickup_boost` (64 each), `target_marker` (64 chevron), `white` (4×4 solid white).

### `UI/`
Theme: dark glass over the painted eras, written up like the Crown's paperwork. Slate surfaces with
hairline edges, flat gold for the one action that matters, single-colour glyphs tinted to whatever
they sit on, and two faces: headings that name things (screens, contracts, eras, verdicts, dialogs,
speakers) are set in Almendra (`UiKit.Title`), and everything you read or press is Alegreya Sans.
Dialogs and other documents (the mission card, modals, the Daily card, pause, results, the
warrant's charter and offers) carry a gold keyline just inside their edge (`UiKit.Keyline`), and
centred headings sit over the logo's arrow in miniature (`UiKit.ArrowRule`). The Royal Warrant is
always the wax seal. The in-game cinematic titles (chapter, cast, boss and verdict cards, the
portal, score popups) use Almendra with an outline (`UiKit.CineTitle`).
* 9-slice frames (`ui_frames.cjs`), drawn at 2× the logical size below; `UiKit.Sliced` passes the
  logical size so the border is read at the same scale. Border 32 unless noted: `panel` (96, deep
  slate glass), `panel_dark` (96, darker and more transparent), `button` (96, slate: secondary),
  `button_gold` (96, flat gold: primary), `button_red` (96, destructive), `button_dark` (96, quiet
  glass), `chip` (64, white and tinted at runtime, border 28: pills, and circles of any size through
  `UiKit.Disc`), `bar_bg`, `bar_fill` (64×32 capsules, border 14), `tooltip` (64, the light
  speech bubble, border 20), `keyline` (96, a lone white hairline with 16 px corners, tinted gold).
* Glyph icons (`ui_glyphs.cjs`), 96×96, flat white, tinted at runtime: ink on gold, cream on
  glass, gold for crowns. `icon_play, icon_pause, icon_back, icon_next, icon_retry, icon_replay,
  icon_home, icon_settings, icon_share, icon_shop, icon_info, icon_check, icon_cross, icon_lock,
  icon_music, icon_sound, icon_vibrate, icon_daily, icon_trophy, icon_bow, icon_outfit, icon_trail,
  icon_ad, icon_quiver, icon_upgrade, icon_timeline, icon_crown`, and one per mission type
  `icon_type_assassination, icon_type_rescue, icon_type_ambush, icon_type_siege, icon_type_hunt,
  icon_type_sabotage, icon_type_boss`. `UiKit.Glyphs` lists the set: add a new glyph there too, or
  it will not be tinted.
* Coloured icons, never tinted: `icon_coin, icon_star, icon_star_empty` (also in `ui_glyphs.cjs`),
  and the illustrated items (`ui_icons.cjs`): `icon_relic, icon_focus, icon_warranty` (an hourglass
  on a wax-sealed scroll: the premium Extended Warranty), one per arrow type `icon_arrow_<id>`, one
  per upgrade track `icon_up_quiver, icon_up_power, icon_up_penetration, icon_up_steering,
  icon_up_focus, icon_up_regen, icon_up_slots`.
* `logo` (1024×512: a typeset wordmark in Alegreya Sans ExtraBold, "ARROW" over "DYNAMICS" with a
  gold arrow streak rising between them and "HOOD BEHAVIOUR" in spaced gold capitals beneath; the
  words span the middle 840 px), `icon` (1024×1024 app icon, no transparency, readable at 60 px),
  `splash_arrow` (512×128 the arrow alone), `seal` (256×256, in `ui_brand.cjs`: the Royal
  Warrant's crimson wax seal with a gold-leaf crown, never tinted), `rule_arrow` (720×48, shown at
  15:1: the logo's arrow as a divider, white and tinted), `era_<id>` (256×256 medallion per era), `portal`
  (512×512 time portal), `portrait_hero`, `portrait_narrator`, `portrait_<eraId>` (256×256 busts:
  the hero, an hourglass emblem, and each era's client).
* Type: the fonts have no ★, ☆ or ▸, so counts pair with the star and relic icons (`UiKit.Stats`).
  Almendra's line is 1.3 em tall; give a heading a box at least that high. `UiKit.Title` shrinks a
  long name to fit its width instead of wrapping. Figures (scores, coins, counts) stay in the sans.
  Alegreya Sans's thin and hair spaces are over 0.4 em wide; `UiKit.Caps` tracks its small capital
  overlines with ordinary spaces (0.145 em).
* Import (`ArtImporter` in `Editor/ProjectSetup.cs`): the frames, `rule_arrow` and the app icon are
  uncompressed; `icon_*`, `logo` and `seal` use ASTC 4×4 so hairlines and glyph strokes stay clean;
  the painted art keeps ASTC 6×6.

## Reviewing

Every generator should finish by writing a contact sheet (`lib.contactSheet`) and the author
should look at it. Things that go wrong: clipped outlines, parts drawn off their anchors (rig
joints then gap or cross), unreadable silhouettes at game size (the camera shows a 1.8 m person
at roughly 60–100 px tall), and props that only read at 400%.
