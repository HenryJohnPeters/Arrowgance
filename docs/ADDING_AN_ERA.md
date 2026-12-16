# Adding an era

The campaign is data-driven, and nothing hard-codes the number of eras. Order, unlocking, the
timeline, the portal transition, daily challenges and achievements all come from `EraCatalog`.
To add another chapter (say, "Viking Vexations"):

1. **Identity.** Add a method to `Content/EraDefs.cs` returning an `EraDef`. Give it:
   - a unique `id` (e.g. `"viking"`), and an `order` after the last era (80);
   - for a premium era, `pack = Balance.PackWarranty` (see below);
   - the name, period, tagline, client and arrival/departure lines;
   - sky, haze, ground and accent colours;
   - the wildlife kinds, a `rewardBow`, and a `rewards` entry for any special arrow it unlocks.
2. **Cast and props.** Register characters in `ActorCatalog` and props/scenery in `PropCatalog` with
   `era = "viking"`. Add a bow to `Balance.Bows` with `era = "viking"` if it awards one.
3. **Missions.** Create `Content/Eras/VikingMissions.cs` with
   `public static MissionDef[] All()` returning 20 missions, the last a Boss. Follow
   [LEVEL_DESIGN.md](LEVEL_DESIGN.md), and use `tools/level.sh Viking validate` and `render` as you go.
   (Add `"Viking"` to the era list in `tools/LevelTool/Program.cs`.)
4. **Register.** Add one line to `Content/ContentRegistry.cs`:
   `Add(EraDefs.Viking(), VikingMissions.All);`
5. **Art.** Following [ART_PIPELINE.md](ART_PIPELINE.md), add the era to `ERA` in `tools/art/lib.cjs`, then generate:
   - props, scenery and character sheets;
   - wildlife;
   - `Backgrounds/viking_far|mid|near`;
   - `Tiles/terrain_viking`, `rock_viking` and `terrain_viking_top`;
   - `UI/era_viking` and `UI/portrait_viking`.
6. **Music.** Add a track id `"viking"` to `MusicBank.Tracks` and compose it. Add its expected mode to
   `Expect` in `tools/AudioTool/Program.cs` and the id to the `Tracks` stub in `tools/verify/stubs/Stubs.cs`.
7. Run `dotnet test tools/Tests`. The suite checks the new era's count, boss, rewards and every
   mission's validity.

Saves are keyed by mission id (`viking_01` … `viking_20`), so existing players keep their
progress. The new era unlocks as soon as they have beaten the previous final boss on its track.

## Premium eras

Eras with a `pack` belong to The Extended Warranty ([PREMIUM_ERAS.md](PREMIUM_ERAS.md)). They form a
second track after the launch campaign:

- `EraCatalog.Next` and `Previous` stay on the era's own track, so the launch story still ends at
  Future Imperfect and its credits.
- The first premium era opens when the pack is owned and the first launch era's boss is beaten;
  each later one when the premium boss before it falls.
- Players who don't own the pack never get its missions as daily contracts, and the star and relic
  totals count owned eras only (`Profile.OwnedMissionCount`).
- Every mission still needs a recorded solution using standard arrows and no upgrades, because a
  buyer can start these eras straight after Medieval Mayhem.
- A premium bow must be a sidegrade: no better than the Mag-Rail Longbow, with a drawback. The
  tests check this.
