using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// The medieval era: Lord Pemberton's alphabetical list, from two toll collectors to Baron
    /// Blackthorne. Missions 1–3 are the onboarding (MedievalOnboarding.cs); 4–7 live here,
    /// 8–14 in MedievalMissionsMid.cs and 15–20 in MedievalMissionsLate.cs.
    ///
    /// Range note for anyone editing: with base stats an unsteered arrow carries about 72 m on the
    /// level (drag included) and steering cannot add energy, so everything a mission requires sits
    /// inside that envelope or has a Boost, a tailwind or a drop on the way to it.
    /// </summary>
    public static partial class MedievalMissions
    {
        public static MissionDef[] All() => new[]
        {
            MedievalOnboarding.AModestProposal(),
            MedievalOnboarding.SteeringCommittee(),
            MedievalOnboarding.TheChandelierClause(),
            LiquidAssets(),
            SuspendedSentence(),
            ACrashingBoar(),
            FireSale(),
            MoatPoint(),
            RunOfTheMill(),
            GallowsHumour(),
            ListsAndGrievances(),
            SiegeMentality(),
            PlanningPermission(),
            GoingWholeHog(),
            RingingEndorsement(),
            CellDivision(),
            BargePole(),
            HostileTakeover(),
            EarlyRelease(),
            FiledUnderB(),
        };

        /// <summary>
        /// Timber watchtower: the Scaffold set piece with the uprights set flush under the deck ends, so
        /// each deck visibly rests on its posts. Returns the walkable y of each floor.
        /// </summary>
        internal static float[] Tower(MissionBuilder m, float x, float baseY, float width, int floors)
        {
            var tops = new float[floors];
            float y = baseY;
            for (int f = 0; f < floors; f++)
            {
                m.Prop("beam", x - width * 0.5f + 0.25f, y);
                m.Prop("beam", x + width * 0.5f - 0.25f, y);
                y += 3f;
                m.Box(Mat.Wood, x, y, width, 0.3f).Flammable();
                y += 0.3f;
                tops[f] = y;
            }
            return tops;
        }

        /// <summary>
        /// Mission 4 — powder kegs. Three casks in a brewhouse, one keg beside them. Over the yard
        /// wall and in at the door, or down through the roof louvre.
        /// </summary>
        public static MissionDef LiquidAssets()
        {
            var m = new MissionBuilder("Liquid Assets", MissionType.Sabotage)
                .Summary("Lord Dunmore brews with Pemberton's stream. Three casks of his best are not to reach market.")
                .Size(110, 44).Archer(10, 6).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Dunmore draws his ale from my stream. My water, his profit. He is next on the list.")
                .Brief("hero", "You want the brewer shot.")
                .Brief("client", "Heavens, no. He owes me rent. I want the ale shot. Three casks, before market day.")
                .Brief("hero", "He keeps his blasting powder in with the beer. That saves me some arithmetic.")
                .Outro("hero", "Three casks, one arrow, and a brewhouse with rather more skylight. It smelled quite good, actually.")
                .Hint("Powder kegs go off when struck, and take their neighbours with them.");

            m.Ground(-10, 6, 36, 6, 42, 8, 120, 8);
            // Yard wall: flat shots stop here, so the arrow has to come over and then duck.
            m.Block(Mat.Stone, 46, 8, 47.2f, 13);
            // Brewhouse: doorway on the left, louvre in the roof, everything else timber.
            m.Block(Mat.Wood, 56, 11.2f, 57, 17);        // front wall above the door
            m.Block(Mat.Wood, 56, 16, 62, 17);           // roof, left of the louvre
            m.Block(Mat.Wood, 67, 16, 81, 17);           // roof, right of the louvre
            m.Block(Mat.Wood, 80, 8, 81, 17);            // back wall
            m.Backdrop(Mat.Wood, 57, 8, 57, 16, 80, 16, 80, 8);

            // The consignment, and the reason it is a short job.
            m.Prop("barrel", 72, 8).Hp(8).Objective();
            m.Prop("barrel", 72.95f, 8).Hp(8).Objective();
            m.Prop("barrel", 72.5f, 9.2f).Hp(8).Objective();
            m.Prop("powder_keg", 74.6f, 8);

            // The taster wanders between the door and the casks: he is in the way of the door route.
            m.Guard("med_guard", 64, 8).Patrol(59, 70).Bark("That's the good batch! Was the good batch.");
            m.Civilian("med_peasant", 51.5f, 8).Busy();

            m.Prop("torch", 57.5f, 9.6f);
            m.Prop("crate_large", 77.5f, 8);
            m.Prop("sack", 60.5f, 8);
            m.Prop("sack", 61.6f, 8);
            m.Prop("barrel", 50, 8);
            m.Prop("barrel", 53.5f, 8);
            m.Prop("crate", 78.9f, 8);

            m.Focus(30, 17);
            m.Coins(38, 17.5f, 55, 10.4f, 5);            // over the wall, in at the door
            m.Coins(50, 21.5f, 63, 18.5f, 3);            // or over the roof to the louvre
            m.Relic(59.6f, 14.4f);                       // up in the rafters above the door

            m.Decor("oak_tree", 22, 6, 1.1f, -2).Decor("oak_tree", 96, 8, 1.2f, -2).Decor("cart", 88, 8).Decor("well", 40.5f, 8, 0.9f)
             .Decor("banner", 56.5f, 13, 1f, 1).Decor("bush", 30, 6).Decor("grass_tuft", 17, 6).Decor("grass_tuft", 104, 8)
             .Decor("rope_coil", 66, 8).Decor("castle_window", 76, 11.5f, 0.8f, -2);
            m.Wildlife("chicken", 50, 8, 3).Wildlife("crow", 70, 17, 2).Wildlife("rabbit", 26, 6, 1);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>
        /// Mission 5 — cages. A friar hangs under the surviving span of a broken bridge. Dive
        /// through the gap and cut the rope, or find the winch brake on the river bed.
        /// </summary>
        public static MissionDef SuspendedSentence()
        {
            var m = new MissionBuilder("Suspended Sentence", MissionType.Rescue)
                .Summary("Brother Anselm hangs in a cage under Hobb's Bridge. He owes Pemberton nine shillings. Fetch him down.")
                .Size(120, 46).Archer(10, 6).Quiver(4).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "Brother Anselm owes me nine shillings. Lord Egbert has hung him under the old bridge, where he cannot earn it.")
                .Brief("hero", "A rescue, then.")
                .Brief("client", "Debt recovery. If the friar happens to survive, so much the better for the debt.")
                .Brief("hero", "Cage, rope, long drop. The cage will break. Friars, in my experience, bounce.")
                .Outro("hero", "Rope cut, cage broken, friar intact. He blessed me, then asked whether I could lend him nine shillings.")
                .Hint("A cage breaks open if it falls three metres or more. Whoever is inside walks away.");

            m.Ground(-10, 6, 26, 6, 38, 16, 42, 16, 42, 5, 80, 5, 80, 16, 130, 16);
            // The bridge lost its middle years ago. The gap is the way in.
            m.Block(Mat.Stone, 40, 16, 50, 17.5f);       // left span, hanging over the river bed
            m.Block(Mat.Stone, 56, 16, 84, 17.5f);       // right span
            m.Block(Mat.Stone, 72, 5, 74, 9.5f);         // stump of the fallen pier

            var cage = m.Hang("cage", 66, 16, 3.5f);
            m.Captive("med_monk", cage).Bark("I can see my priory from here. It is not a comfort.");
            // The winch brake, for those who would rather not thread a rope.
            m.Lever(61.5f, 5).Does(cage.rope, Verb.Release);

            m.Guard("med_guard", 64, 5).Patrol(58, 70).Bark("He's been singing psalms since Tuesday.");
            m.Guard("med_archer", 61, 17.5f);

            m.Prop("crate", 76, 5);
            m.Prop("barrel", 77.2f, 5);
            m.Prop("sack", 80, 17.5f);
            m.Prop("crate", 81.2f, 17.5f);

            m.Focus(33, 22);
            m.Coins(43, 21.5f, 53, 17.5f, 4);            // over the stub and into the gap
            m.Coin(58.5f, 13.5f).Coin(62, 14.2f);        // then along under the span
            m.Relic(45.5f, 8);                           // under the broken stub, back the way you came

            m.Decor("tent", 94, 16, 1f, -1).Decor("oak_tree", 18, 6, 1.1f, -2).Decor("oak_tree", 104, 16, 1.2f, -2).Decor("cart", 45, 17.5f)
             .Decor("banner", 78, 17.5f, 1f, 1).Decor("bones", 54, 5).Decor("rope_coil", 60.4f, 5).Decor("bush", 30, 9.3f)
             .Decor("rock_small", 48, 5).Decor("grass_tuft", 112, 16).Decor("rock_small", 68, 5, 0.8f);
            m.Wildlife("crow", 66, 18.5f, 3).Wildlife("rabbit", 21, 6, 2).Wildlife("crow", 94, 21, 2);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.ArrowsAtMost, 1);
            return m.Build();
        }

        /// <summary>
        /// Mission 6 — the first hunt. The boar runs a sunken lane under a great oak with a
        /// deadfall slung from its limb. Through the root arch, pull up, cut the rope on time.
        /// </summary>
        public static MissionDef ACrashingBoar()
        {
            var m = new MissionBuilder("A Crashing Boar", MissionType.Hunt)
                .Summary("The Beast of Little Dribbling has eaten a fence, a turnip crop and most of a bailiff.")
                .Size(130, 46).Archer(10, 8).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "The Beast of Little Dribbling. Nine hundredweight of pig. It has eaten my fence, my turnips and one of my bailiffs.")
                .Brief("hero", "It's on the list?")
                .Brief("client", "Under B. It has never once paid rent.")
                .Brief("hero", "Arrows will only annoy it. The foresters have slung a rock from the old oak. I'll see it lands somewhere useful.")
                .Outro("hero", "One boar, considerably flatter. The village wants to roast it. The bow hummed all through supper.")
                .Hint("Big animals shrug off arrows. Find the rope with something heavy on the end, and mind your timing.");

            // Sunken lane between the archer's bank and a rocky hillside.
            m.Ground(-10, 8, 28, 8, 34, 4, 66, 4, 72, 11, 77.5f, 12, 77.5f, 20, 140, 20);
            // The oak: its roots arch over the lane, its crown keeps the rain and the lobbed arrows off.
            m.Block(Mat.Wood, 46, 7.5f, 50, 22);                                   // trunk
            m.Block(Mat.Wood, 50, 19, 67, 20);                                     // the limb
            m.Solid(Mat.Wood, 38, 22, 40, 25, 48, 27, 60, 27, 68, 25, 70, 22);     // crown
            m.Backdrop(Mat.Wood, 44, 4, 46, 7.5f, 50, 7.5f, 52, 4);                // root mass behind the arch
            // A lip of rock over the ledge on the far side.
            m.Solid(Mat.Stone, 69, 20, 70.5f, 16, 77.5f, 16, 77.5f, 20);

            // The foresters' deadfall, and a loose boulder for those who dislike timing.
            m.Hang("boulder_large", 63, 19, 4);
            m.Prop("boulder_large", 74.6f, 11.7f).Precarious();

            m.Target("med_boar", 56, 4).Patrol(36, 66).Bark("SKREEEEE.");

            // Up on the hill: the foresters who rigged the deadfall, keeping well out of it.
            m.Building(Mat.Wood, 97, 105, 20, 1, 4f);
            m.Civilian("med_peasant", 88, 20).Busy();
            m.Civilian("med_peasant", 92.5f, 20).Bark("We just do the ropes. Pig's your department.");
            m.Prop("barrel", 103.5f, 20);
            m.Prop("sack", 94.5f, 20);

            m.Prop("torch", 50.3f, 9.5f);

            m.Focus(40, 6.5f);                            // just before the root arch
            m.Coins(36, 7, 44, 6, 3);
            m.Coins(53, 8, 61, 15.5f, 3);                 // pull up towards the rope
            m.Boost(52, 30.5f);                           // over the crown, for the hide on the hill
            m.Coin(64, 21).Coin(60, 21);                  // between limb and crown; only open from the far side
            m.Relic(101.5f, 21.3f);                       // in the foresters' hide, a boost away

            m.Decor("oak_tree", 18, 8, 1.2f, -2).Decor("oak_tree", 90, 20, 1.3f, -2).Decor("oak_tree", 104, 20, 1.1f, -2).Decor("oak_tree", 120, 20, 1.2f, -2)
             .Decor("bush", 24, 8).Decor("bush", 84, 20).Decor("bones", 42, 4).Decor("bones", 61, 4).Decor("rock_small", 37, 4)
             .Decor("grass_tuft", 14, 8).Decor("grass_tuft", 98, 20).Decor("rope_coil", 51, 20);
            m.Wildlife("rabbit", 22, 8, 3).Wildlife("crow", 55, 29, 4).Wildlife("rabbit", 96, 20, 2);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.FindRelic);
            return m.Build();
        }

        /// <summary>
        /// Mission 7 — fire. A timber fort with a beacon outside it. Light the arrow off the beacon
        /// and bring it down on the gatehouse, burst the oil on the walkway, or find the powder.
        /// </summary>
        public static MissionDef FireSale()
        {
            var m = new MissionBuilder("Fire Sale", MissionType.Siege)
                .Summary("Sir Hubert's new fort stands on Pemberton's meadow. It is entirely timber. The gate must go.")
                .Size(140, 48).Archer(10, 6).Quiver(5).Time(TimeOfDay.Night)
                .Brief("client", "Sir Hubert has built a fort on my lower meadow. Timber, all of it. He says the stone is 'on order'.")
                .Brief("hero", "The bow has taken to fire lately. Pass a shaft through anything burning and it stays lit.")
                .Brief("client", "Then burn his gate. Only the gate. I mean to seize the rest and I shan't pay for repairs.")
                .Brief("hero", "Fire isn't known for its restraint. I'll mention your wishes to it.")
                .Outro("hero", "The gate burned. So did the gatehouse, the hay and a fair amount of Sir Hubert's dignity. Only the gate is on the invoice.")
                .Hint("Fly an arrow through an open flame and it catches. Burning arrows light hay, timber and powder.");

            m.Ground(-10, 6, 30, 6, 36, 8, 44, 8, 47, 6.5f, 50, 6.5f, 53, 8, 150, 8);
            // Beacon mast outside the ditch: the only flame a plain arrow can borrow on the way in.
            m.Block(Mat.Wood, 39.8f, 8, 40.2f, 23.4f);
            m.Prop("torch", 40, 23.4f);

            // Gatehouse: gate, two posts, a walkway, a plank parapet and the defenders' oil.
            m.Prop("gate", 58, 8);
            m.Box(Mat.Wood, 54.4f, 8, 0.5f, 4).Static().Flammable().Hp(30);
            m.Box(Mat.Wood, 61.6f, 8, 0.5f, 4).Static().Flammable().Hp(30);
            m.Box(Mat.Wood, 58, 12, 8, 0.6f).Static().Flammable().Hp(40);
            m.Prop("siege_tower_wall", 54.4f, 12.6f);
            m.Prop("cauldron", 56.6f, 12.6f).Hp(9);
            m.Guard("med_archer", 59.6f, 12.6f).Bark("Fire drill's Thursday. Is it Thursday?");
            m.Prop("hay_bale", 56.6f, 8);
            m.Prop("hay_bale", 56.6f, 9);
            m.Prop("powder_keg", 59.4f, 8);
            m.Prop("powder_keg", 60.5f, 8);

            // Bailey: a watchtower on its own hay, and the hall at the back.
            var tower = Tower(m, 72, 8, 4, 2);
            m.Guard("med_archer", 72, tower[1]);
            m.Prop("hay_bale", 72, 8);
            m.Guard("med_guard", 66, 8).Patrol(63.5f, 69);
            var hall = m.Building(Mat.Wood, 86, 100, 8, 2, 4.5f);
            m.Guard("med_noble", 95, hall[1]).Bark("It was the cheaper quote! The cheaper quote!");
            m.Prop("hay_bale", 90, hall[0]);
            m.Prop("hay_bale", 91.5f, hall[0]);
            m.Prop("barrel", 97, hall[0]);
            m.Prop("crate", 97.5f, hall[1]);

            // Hay cart on the approach, for anyone who arrives already alight.
            m.Prop("hay_bale", 42.5f, 8);
            m.Prop("hay_bale", 48.5f, 6.5f);
            m.Prop("torch", 62.2f, 13.2f);
            m.Prop("torch", 85.6f, 13.4f);

            m.Focus(33, 21);
            m.Coins(42, 23.5f, 52, 17, 4);               // off the beacon and down onto the walkway
            m.Boost(46, 25.5f);                          // or straight on, for the hall
            m.Coins(58, 25, 78, 19, 4);
            m.Relic(96.5f, 14.6f);                       // upstairs in the hall, behind Sir Hubert

            m.Decor("tent", 78.5f, 8, 1f, -1).Decor("banner", 58, 12.6f, 1f, -1).Decor("banner", 93, 17, 1f, -2).Decor("cart", 44.5f, 8, 1f, -1)
             .Decor("oak_tree", 20, 6, 1.1f, -2).Decor("oak_tree", 118, 8, 1.3f, -2).Decor("oak_tree", 130, 8, 1.1f, -2).Decor("shield_wall", 54.4f, 9.5f, 1f, 1)
             .Decor("bush", 27, 6).Decor("well", 81.5f, 8, 0.9f, -1).Decor("grass_tuft", 110, 8).Decor("rope_coil", 64, 8);
            m.Wildlife("chicken", 68, 8, 4).Wildlife("crow", 40, 25, 2).Wildlife("rabbit", 24, 6, 2).Wildlife("chicken", 104, 8, 2);

            m.Optional(OptKind.StandardOnly).Optional(OptKind.DestroyPieces, 10);
            return m.Build();
        }
    }
}
