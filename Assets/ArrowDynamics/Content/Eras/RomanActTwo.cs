using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Roman missions 6–12: two mechanics at a time, moving parts and the first real steering.
    /// Mission 6 is the Pilum Tip's shop window (a shield rank and a chain) but, like all of them,
    /// can be finished with standard arrows.
    /// </summary>
    public static class RomanActTwo
    {
        /// <summary>Mission 6 — a centurion behind a rank of shields, a ballista stone on a chain overhead.</summary>
        public static MissionDef RankAndFile()
        {
            var m = new MissionBuilder("Rank and File", MissionType.Assassination)
                .Summary("Centurion Durus drills behind four shields and under a ballista stone somebody left on a chain.")
                .Size(140, 46).Archer(8, 12).Quiver(4).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "Centurion Durus drills the Champion's street gangs in what he is pleased to call public order, and has begun asking after my whereabouts.")
                .Brief("hero", "He's behind four shields and inside a breastplate.")
                .Brief("client", "Which I mention only in case it bears upon equipment. The smith's new points, say. Or the stone his engineers have left hanging overhead.")
                .Brief("hero", "A chain wants a heavier arrow, or the winch on the tower. And someone has stacked pitch behind the rank. I'll manage.")
                .Outro("hero", "A rank of shields is a fine thing from the front. Nobody ever drills them to look up.")
                .Hint("Shields stop frontal shots and chains shrug off plain arrows. Pilum Tips mind neither. Otherwise find the winch, or go round.");

            m.Ground(-10, 12, 16, 12, 22, 6, 150, 6);

            // The rank, the centurion behind it, and the pitch pots between them.
            m.Guard("rom_legionary", 48, 6).Shield().Bark("Shields up. Eyes front. That's the whole job.");
            m.Guard("rom_legionary", 49.3f, 6).Shield();
            m.Guard("rom_legionary", 50.6f, 6).Shield();
            m.Guard("rom_legionary", 51.9f, 6).Shield();
            m.Target("rom_legionary", 54.8f, 6).Hp(20).Bark("Again. And this time as if you were being paid.");
            m.Prop("oil_amphora", 53.2f, 6);
            m.Prop("oil_amphora", 53.9f, 6);

            // The engineers' gantry: gate tower, jib, and a ballista stone on a chain over the centurion.
            m.Block(Mat.Stone, 62, 6, 65, 20);
            m.Block(Mat.Stone, 62, 20, 62.5f, 21.4f);                 // merlon in front of the winch
            m.Block(Mat.Wood, 53, 18, 62, 18.6f);
            var stone = m.Prop("boulder_large", 54.8f, 12);
            var chain = m.Rope(54.8f, 18, stone).Chain();
            m.Lever(63.6f, 20).Does(chain, Verb.Break);
            m.Guard("rom_auxiliary", 64.4f, 20).Bark("Nobody touches the winch.");
            m.Prop("torch", 61.7f, 11);

            // Armoury lean-to behind the tower (open to the right): the relic is in it.
            m.Platform(Mat.Stone, 65, 71.5f, 11.5f, 0.5f);
            m.Prop("crate", 69.5f, 6);
            m.Prop("trident_rack", 73.5f, 6);

            // Barrack block and parade-ground furniture.
            m.Building(Mat.Stone, 92, 112, 6, 2);
            m.Civilian("rom_citizen", 100, 6).Busy();
            m.Guard("rom_legionary", 84, 6).Patrol(78, 90);
            m.Prop("crate", 40, 6);
            m.Prop("crate", 41.1f, 6);
            m.Prop("barrel", 38.6f, 6);
            m.Prop("brazier", 44.5f, 6);

            m.Focus(60, 26);
            m.Coins(36, 20, 46, 17, 4);
            m.Coins(68, 24, 75, 16, 3);
            m.Relic(66.8f, 7.6f);

            m.Decor("eagle_standard", 57.5f, 6).Decor("eagle_standard", 46.5f, 6).Decor("laurel_banner", 63.5f, 12, 1f, 1).Decor("torch_stand", 91, 6)
             .Decor("cypress", 4, 12, 1f, -2).Decor("arch", 122, 6, 1.2f, -2).Decor("market_cart", 30, 6, 1f, -1).Decor("bust", 113.5f, 6)
             .Decor("rock_small", 20.5f, 7.5f).Decor("laurel_banner", 102, 10, 1f, -1);
            m.Wildlife("dove", 63.5f, 21.5f, 2).Wildlife("goat", 128, 6, 2).Wildlife("dove", 100, 14, 3);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.StandardOnly);
            return m.Build();
        }

        /// <summary>Mission 7 — a dry dock under the aqueduct. Burn the barge, then let the water in (in that order).</summary>
        public static MissionDef LaunchParty()
        {
            var m = new MissionBuilder("Launch Party", MissionType.Sabotage)
                .Summary("Senator Luxurius launches his pleasure barge tomorrow. Burn it in the dry dock, then let the aqueduct in.")
                .Size(150, 50).Archer(8, 20).Quiver(4).Time(TimeOfDay.Dawn).Weather(Weather.Rain)
                .Brief("client", "Senator Luxurius has built a pleasure barge with money that was, in a sense I am not at liberty to define, on its way to me.")
                .Brief("client", "It lies in a dry dock beneath the aqueduct's settling tower. One sluice separates it from the sea it was promised.")
                .Brief("hero", "Burn it first, then flood it. The other way round I'm shooting at a wet boat.")
                .Brief("client", "I leave the order of events entirely to whichever act of the gods occurs.")
                .Outro("hero", "Burnt to the waterline, then given a waterline. The aqueduct didn't even slow down. I could watch it all day.")
                .Hint("Water puts fire out. Burn what needs burning before you open the sluice, and mind the block on the hoist.");

            m.Ground(-10, 20, 14, 20, 30, 6, 42, 6, 42, 2, 78, 2, 78, 6, 160, 6);
            var water = m.Water(42, 2, 78, 5.6f).Off();

            // The barge on its stocks, pitch on deck, and the masons' block hanging over it.
            m.Box(Mat.Wood, 56, 2, 12f, 2.2f).Objective().Flammable().Hp(50);
            m.Prop("oil_amphora", 53, 4.2f);
            m.Prop("oil_amphora", 59, 4.2f);
            m.Backdrop(Mat.Wood, 62.4f, 2, 62.4f, 23.6f, 63.4f, 23.6f, 63.4f, 2);
            m.Block(Mat.Wood, 50, 23, 63.4f, 23.6f);
            m.Hang("stone_block", 56, 23, 8);

            // A torch on a post, on the natural line from the hill to the deck.
            m.Backdrop(Mat.Wood, 35.8f, 6, 35.8f, 13, 36.2f, 13, 36.2f, 6);
            m.Prop("torch", 36, 13);

            // Settling tower and aqueduct; the sluice is on the tower's face, behind the scaffold.
            m.Block(Mat.Stone, 80, 6, 88, 24);
            m.Block(Mat.Stone, 80, 24, 160, 27);
            m.Backdrop(Mat.Stone, 104, 6, 104, 24, 108, 24, 108, 6);
            m.Backdrop(Mat.Stone, 124, 6, 124, 24, 128, 24, 128, 6);
            m.Backdrop(Mat.Stone, 144, 6, 144, 24, 148, 24, 148, 6);
            RomanKit.Sluice(m, 79.75f, 8.2f, water).Objective();

            var decks = RomanKit.Staging(m, 75.9f, 2, 3.4f, 3);
            m.Guard("rom_legionary", 75.9f, decks[1]).Shield().Bark("Nobody opens that till the Senator says.");
            m.Guard("rom_auxiliary", 75.9f, decks[2]);
            m.Guard("rom_legionary", 46, 2).Patrol(44, 48.5f);
            m.Guard("rom_gladiator", 68, 2).Patrol(64.5f, 72);
            m.Civilian("rom_citizen", 35, 6).Patrol(31.5f, 40).Bark("I caulked that. Twice.");

            m.Prop("crate", 39.5f, 6);
            m.Prop("barrel", 82, 27);
            m.Prop("amphora", 83.2f, 27);

            m.Focus(62, 28);
            m.Coins(66, 20, 78.5f, 13.5f, 5);
            m.Coins(22, 20, 32, 15, 3);
            m.Relic(75.9f, 3.4f);

            m.Decor("rope_coil", 44, 2).Decor("rope_coil", 79, 6).Decor("market_cart", 94, 6, 1f, -1).Decor("cypress", 100, 6, 1.1f, -2)
             .Decor("arch", 116, 6, 1.6f, -2).Decor("arch", 136, 6, 1.6f, -2).Decor("bush", 24, 12).Decor("torch_stand", 89, 6)
             .Decor("laurel_banner", 56, 4.2f, 1f, -1).Decor("eagle_standard", 61, 4.2f, 0.8f, -1);
            m.Wildlife("seagull", 58, 30, 3).Wildlife("dove", 96, 27, 4).Wildlife("goat", 112, 6, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.AllHostiles);
            return m.Build();
        }

        /// <summary>Mission 8 — the Circus. Two drivers who must not finish, one who must, and things hung over the track.</summary>
        public static MissionDef FirstPastThePost()
        {
            var m = new MissionBuilder("First Past the Post", MissionType.Ambush)
                .Summary("Cautus has backed the Whites. The two Green drivers must not finish. The White one, ideally, should.")
                .Size(170, 46).Archer(8, 18).Quiver(5).Time(TimeOfDay.Day).TimeLimit(75)
                .Brief("client", "I have placed a sum on the Whites, through a cousin, who has placed it through a freedman, who does not exist.")
                .Brief("client", "The Green drivers belong to the Champion's stable and are favoured to win, which I regard as a clerical error.")
                .Brief("hero", "Moving chariots. They pass the gate and the lap counters every few breaths.")
                .Brief("client", "The White driver is an investment. Kindly leave him the shape he is.")
                .Outro("hero", "The Whites won by a clear length and two funerals. I'm told that's a record.")
                .Hint("Chariots burn, and things hung over a track can be dropped on whoever is passing. Lead the target; slow time to judge it.");

            m.Ground(-10, 18, 14, 18, 20, 6, 88, 6, 88, 3.4f, 91, 3.4f, 91, 6, 180, 6);
            m.Backdrop(Mat.Stone, 30, 6, 30, 7.6f, 160, 7.6f, 160, 6);      // the spina, behind the lane

            // Three chariots shuttling the straight. Two Greens (targets) and the White (leave him be).
            var greenA = m.Prop("chariot", 30, 6).Path(14f, LoopMode.PingPong, 160, 6.75f).Dwell(0.6f);
            var greenB = m.Prop("chariot", 160, 6).Path(13f, LoopMode.PingPong, 30, 6.75f).Dwell(0.6f);
            var white = m.Prop("chariot", 96, 6).Path(12f, LoopMode.PingPong, 160, 6.75f, 30, 6.75f).Dwell(0.6f);
            m.Target("rom_gladiator", 30, 7.5f).On(greenA).Bark("Forty-one wins. Count them.");
            m.Target("rom_auxiliary", 160, 7.5f).On(greenB);
            m.Civilian("rom_citizen", 96, 7.5f).On(white).Bark("Why is everyone looking at me?");

            // A torch on the barrier below the stands: a burning chariot is a finished chariot.
            m.Backdrop(Mat.Wood, 23.8f, 6, 23.8f, 11, 24.2f, 11, 24.2f, 6);
            m.Prop("torch", 24, 11);

            // The starting gate: a lintel over the lane with lamp oil slung beneath it and bronzes on its edge.
            m.Backdrop(Mat.Stone, 44, 6, 44, 13, 45.5f, 13, 45.5f, 6);
            m.Backdrop(Mat.Stone, 54.5f, 6, 54.5f, 13, 56, 13, 56, 6);
            m.Block(Mat.Stone, 44, 13, 56, 14.5f);
            m.Hang("oil_amphora", 48, 13, 2.2f);
            m.Hang("oil_amphora", 52, 13, 2.2f);
            RomanKit.LooseBronze(m, 56, 14.5f, 1);
            m.Guard("rom_auxiliary", 49, 14.5f).Bark("Stewards' enquiry.");

            // The lap counters: three bronze dolphins on ropes over the lane.
            m.Backdrop(Mat.Wood, 65, 6, 65, 17.6f, 66, 17.6f, 66, 6);
            m.Backdrop(Mat.Wood, 77, 6, 77, 17.6f, 78, 17.6f, 78, 6);
            m.Block(Mat.Wood, 65, 17, 78, 17.6f);
            foreach (float x in new[] { 68f, 71.5f, 75f })
            {
                var dolphin = RomanKit.Bronze(m, x, 12);
                m.Rope(x, 17, dolphin);
            }

            m.Focus(40, 22);
            m.Focus(62, 22);
            m.Coins(30, 14, 42, 16, 4);
            m.Coins(80, 14, 87, 9, 4);
            m.Relic(89.5f, 4.4f);

            m.Decor("eagle_standard", 34, 6).Decor("bust", 60, 6).Decor("laurel_banner", 50, 14.5f, 1f, -1).Decor("eagle_standard", 96, 6)
             .Decor("arch", 110, 6, 1.5f, -2).Decor("arch", 130, 6, 1.5f, -2).Decor("arch", 150, 6, 1.5f, -2).Decor("torch_stand", 162, 6)
             .Decor("bust", 120, 6).Decor("laurel_banner", 3, 18, 1f, -1).Decor("cypress", 168, 6, 1f, -2);
            m.Wildlife("dove", 71, 18, 4).Wildlife("dove", 120, 9, 3).Wildlife("seagull", 100, 30, 2);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.EnvironmentKills, 1);
            return m.Build();
        }

        /// <summary>Mission 9 — a stepped quarry. Three overseers on three benches; the prisoners are downhill of a boulder.</summary>
        public static MissionDef HardLabour()
        {
            var m = new MissionBuilder("Hard Labour", MissionType.Rescue)
                .Summary("Two masons who know where Cautus keeps things are breaking rocks. Remove three overseers; the masons will walk.")
                .Size(150, 70).Archer(8, 48).Quiver(5).Time(TimeOfDay.Dusk).Weather(Weather.Dust)
                .Brief("client", "Two masons, who built a strongroom for me and know where its second door is, have been sent to the quarries by a magistrate I failed to anticipate.")
                .Brief("client", "Dead they are of no use to me. Alive and talkative they are of considerable use to others. Remove their overseers and they will find their own way out.")
                .Brief("hero", "Three overseers on three levels. One under a hoist, one below a loose boulder, one up a scaffold that has seen better centuries.")
                .Outro("hero", "Hoist, boulder, scaffold. The masons walked out past all three and never looked up. Craftsmen.")
                .Hint("Prisoners who are not caged walk free once every overseer is down. Mind where a rolling stone stops.");

            // Rim, three benches stepping down to the right, the quarry floor, the far face.
            m.Ground(-10, 48, 16, 48, 22, 38, 40, 38, 46, 28, 68, 28, 74, 18, 92, 18, 98, 8, 140, 8, 146, 34, 160, 34);

            // Bench one: the whip-man under the hoisted block, and the boulder poised on the lip.
            m.Backdrop(Mat.Wood, 33, 38, 33, 54.6f, 33.8f, 54.6f, 33.8f, 38);
            m.Block(Mat.Wood, 24, 54, 33.8f, 54.6f);
            m.Hang("stone_block", 30, 54, 8.6f);
            m.Target("rom_gladiator", 30, 38).Bark("Put your back into it. Then put his back into it.");
            m.Guard("rom_auxiliary", 25.5f, 38);
            m.Prop("boulder", 40.7f, 38.05f).Precarious();

            // Bench two: a shielded overseer on his beat, and an uncut pillar that stops whatever rolls.
            m.Target("rom_legionary", 56, 28).Patrol(50, 63).Shield();
            m.Block(Mat.Stone, 66.5f, 28, 68, 33.5f);
            m.Prop("crate", 64.6f, 28);

            // Bench three: the masons.
            m.Hostage("rom_citizen", 80, 18).Busy().Bark("We signed for the strongroom. Nobody mentioned quarries.");
            m.Hostage("rom_citizen", 83, 18).Busy();
            m.Guard("rom_auxiliary", 88.5f, 18);
            m.Prop("stone_block", 77, 18);
            m.Prop("brazier", 90.6f, 18);

            // Quarry floor: the third overseer watching from the top of rotten staging; pitch at its foot.
            var floors = RomanKit.Staging(m, 100.4f, 8, 3.4f, 3, true);
            m.Target("rom_legionary", 100.4f, floors[2]).Shield().Bark("I can see all of you from here.");
            m.Prop("oil_amphora", 102.9f, 8);
            m.Prop("oil_amphora", 103.6f, 8);
            var sledge = m.Box(Mat.Stone, 107, 8, 3f, 1f).Unbreakable().Path(2.5f, LoopMode.PingPong, 116, 8.5f).Dwell(1f);
            m.Guard("rom_auxiliary", 107, 9).On(sledge);

            // An undercut shelf at the far end of the floor: the relic is beneath it.
            m.Platform(Mat.Stone, 119, 127, 13.5f, 1.2f);
            m.Block(Mat.Stone, 126, 8, 127, 12.3f);

            m.Focus(52, 44);
            m.Focus(96, 26);
            m.Boost(60, 56);
            m.Coins(44, 48, 56, 54, 4);
            m.Coins(104, 22, 114, 12, 4);
            m.Relic(123, 10);

            m.Decor("rock_small", 26, 38).Decor("rock_small", 60, 28).Decor("rock_small", 86, 18).Decor("rock_small", 112, 8).Decor("rope_coil", 34.5f, 38)
             .Decor("market_cart", 132, 8, 1f, -1).Decor("cypress", 3, 48, 1f, -2).Decor("bush", 150, 34).Decor("rope_coil", 78.5f, 18)
             .Decor("torch_stand", 96.8f, 8.4f).Decor("bones", 136, 8);
            m.Wildlife("goat", 152, 34, 2).Wildlife("goat", 12, 48, 1).Wildlife("dove", 67, 34, 3);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.Distance, 100);
            return m.Build();
        }

        /// <summary>Mission 10 — a temple treasury. A door that only burns and a strongbox under a hole in the roof.</summary>
        public static MissionDef SacredTrust()
        {
            var m = new MissionBuilder("Sacred Trust", MissionType.Siege)
                .Summary("The Champion's faction banks with the Temple of Fortuna. The door and the strongbox behind it are both timber.")
                .Size(150, 50).Archer(8, 16).Quiver(5).Time(TimeOfDay.Night)
                .Brief("client", "The Champion's faction banks with the Temple of Fortuna, on the theory that nobody robs a goddess.")
                .Brief("client", "I propose no robbery. A fire is not a robbery. A fire is an event, and the treasury door and the strongbox behind it are, I note, both timber.")
                .Brief("hero", "Lamp oil by the front door, a hole in the roof over the altar, and two guards under a column that is standing on a wedge.")
                .Outro("hero", "The goddess of luck kept her roof. Her depositors were less fortunate.")
                .Hint("Doors and strongboxes shrug off arrows but not fire. There is lamp oil by the door, and the roof is open over the altar.");

            m.Ground(Mat.Stone, -10, 6, 30, 6, 40, 10, 96, 10, 96, 6, 160, 6);
            m.Block(Mat.Stone, -10, 6, 14, 16);                       // the roof opposite

            // Votive columns on the podium, wedged on the stair side, with the porch guards in their shadow.
            float capA = RomanKit.WedgedColumn(m, 44, 10, 3, -1);
            RomanKit.Bronze(m, 44, capA);
            float capB = RomanKit.WedgedColumn(m, 50, 10, 3, -1);
            RomanKit.Bronze(m, 50, capB);
            m.Guard("rom_gladiator", 41, 10).Bark("Deposits only.");
            m.Guard("rom_gladiator", 42.4f, 10);

            // The cella: door in front, oculus over the altar, strongbox at the back.
            m.Block(Mat.Stone, 56.8f, 14.5f, 58.3f, 21);
            m.Block(Mat.Stone, 56.8f, 19.5f, 68, 21);
            m.Block(Mat.Stone, 71, 19.5f, 86, 21);
            m.Block(Mat.Stone, 84.5f, 10, 86, 21);
            m.Backdrop(Mat.Stone, 58.3f, 10, 58.3f, 19.5f, 84.5f, 19.5f, 84.5f, 10);
            m.Box(Mat.Wood, 57.55f, 10, 0.6f, 4.5f).Static().Objective().Flammable().Hp(80);
            m.Prop("oil_amphora", 55.2f, 10);
            m.Prop("oil_amphora", 55.9f, 10);
            m.Prop("brazier", 53.4f, 10);
            m.Prop("torch", 53.4f, 15);

            m.Block(Mat.Stone, 58.3f, 16, 60.3f, 16.6f);              // bracket inside, over the door guard
            RomanKit.LooseBronze(m, 60.3f, 16.6f, 1);
            m.Guard("rom_legionary", 60.9f, 10).Shield();

            m.Prop("brazier", 69.5f, 10);                             // the altar fire, under the oculus
            m.Prop("torch", 72.2f, 15.4f);
            m.Prop("torch", 73.3f, 14.2f);
            m.Box(Mat.Wood, 77, 10, 2.4f, 1.6f).Objective().Flammable().Hp(40);
            m.Prop("oil_amphora", 74.6f, 10);
            m.Prop("oil_amphora", 75.3f, 10);
            m.Civilian("rom_citizen", 82.5f, 10).Sit().Bark("The goddess is not receiving.");

            m.Focus(63, 26);
            m.Coins(56, 25, 67, 22.5f, 4);
            m.Coins(26, 19, 36, 18, 3);
            m.Relic(82.6f, 17.6f);

            m.Decor("laurel_banner", 57.5f, 16, 1f, 1).Decor("torch_stand", 46.6f, 10).Decor("mosaic", 78, 13, 1.2f, -2).Decor("bust", 80.5f, 10, 1f, -1)
             .Decor("cypress", 20, 6, 1.1f, -2).Decor("cypress", 102, 6, 1.2f, -2).Decor("arch", 118, 6, 1.3f, -2).Decor("fountain", 132, 6, 1f, -1)
             .Decor("market_cart", 24.5f, 6, 1f, -1).Decor("eagle_standard", 64, 21).Decor("bust", 3, 16);
            m.Wildlife("dove", 76, 21, 4).Wildlife("dove", 110, 6, 2).Wildlife("goat", 126, 6, 1);

            m.Optional(OptKind.AllHostiles).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 11 — a villa in cross-section. Three targets in three rooms, guests in a fourth.</summary>
        public static MissionDef HouseRules()
        {
            var m = new MissionBuilder("House Rules", MissionType.Assassination)
                .Summary("Three men dine at Senator Rapax's villa: the Senator, his lanista and the Champion's bookkeeper. The rest are guests.")
                .Size(140, 50).Archer(8, 14).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "Three gentlemen dine tonight at the villa of Senator Rapax: the Senator, his lanista, and the man who keeps the Champion's books.")
                .Brief("client", "The other guests are, for the present, friends of mine. A friend is a voter one has not yet disappointed.")
                .Brief("hero", "One on the balcony, one in the courtyard, one in the study. The house is open to the sky in the middle.")
                .Brief("client", "I was not there, I did not dine, and the fish, I am told, was excellent.")
                .Outro("hero", "Balcony, courtyard, study. Nobody spilt the wine. I've had rowdier suppers in a monastery.")
                .Hint("The courtyard is open to the sky: drop an arrow in and turn it. Balconies stand on timber, and a ceiling is only a floor seen from below.");

            m.Ground(-10, 14, 14, 14, 22, 6, 150, 6);

            // Front balcony on rotten staging: the Senator, behind a shield.
            var balcony = RomanKit.Staging(m, 37.4f, 6, 4f, 2, true);
            m.Target("rom_senator", 38.3f, balcony[1]).Bark("I never forget a face. I shall need yours.");
            m.Guard("rom_legionary", 36.4f, balcony[1]).Shield();

            // Front range: dining room on the ground floor, solid above.
            m.Block(Mat.Stone, 40, 8.8f, 54.8f, 16.3f);
            m.Backdrop(Mat.Stone, 40, 6, 40, 8.8f, 54.8f, 8.8f, 54.8f, 6);
            m.Civilian("rom_citizen", 44, 6).Sit().Bark("Is there more of the fish?");
            m.Civilian("rom_citizen", 47, 6).Sit();
            m.Civilian("rom_citizen", 50, 6).Sit();

            // Courtyard, open to the sky, with a bronze on the builders' hoist over the lanista.
            m.Block(Mat.Wood, 62, 15.5f, 68, 16);
            var bronze = RomanKit.Bronze(m, 64, 10.5f);
            m.Rope(64, 15.5f, bronze);
            m.Target("rom_gladiator", 64, 6).Bark("I train them to duck. Watch.");
            m.Prop("brazier", 57, 6);
            m.Prop("torch", 60, 12);

            // Back range: study below, gallery above. One span of the gallery floor is a rotten board under the strongbox.
            m.Block(Mat.Stone, 68, 8.8f, 68.8f, 11);
            m.Block(Mat.Stone, 68.8f, 10.5f, 70.5f, 11);
            m.Block(Mat.Stone, 73.5f, 10.5f, 82.8f, 11);
            RomanKit.Chock(m, 72, 10.5f, 3f, 0.5f);
            m.Prop("weight", 72, 11);
            m.Block(Mat.Stone, 68, 15.5f, 82.8f, 16.3f);
            m.Block(Mat.Stone, 82, 6, 82.8f, 16.3f);
            m.Backdrop(Mat.Stone, 68.8f, 6, 68.8f, 15.5f, 82, 15.5f, 82, 6);
            m.Target("rom_senator", 72, 6).Sit().Bark("The books balance. They always balance.");
            m.Prop("amphora", 79.5f, 6);
            m.Prop("amphora", 80.3f, 6);
            m.Prop("crate", 78, 11);

            m.Guard("rom_legionary", 96, 6).Patrol(90, 104);

            m.Focus(58, 22);
            m.Coins(50, 22, 60, 18, 4);
            m.Coins(70, 14, 78, 13, 3);
            m.Relic(80.6f, 12.6f);

            m.Decor("fountain", 60, 6, 0.9f, -2).Decor("cypress", 28, 6, 1.2f, -2).Decor("cypress", 88, 6, 1.2f, -2).Decor("vine_trellis", 96, 6, 1.2f, -2)
             .Decor("bust", 55.8f, 6, 1f, -1).Decor("mosaic", 47, 11, 1.4f, 1).Decor("laurel_banner", 41, 12.6f, 1f, 1).Decor("torch_stand", 67, 6)
             .Decor("vine_trellis", 104, 6, 1.2f, -2).Decor("fountain", 114, 6, 1.1f, -1).Decor("bush", 18, 10).Decor("cypress", 124, 6, 1.1f, -2);
            m.Wildlife("dove", 47, 16.5f, 3).Wildlife("dove", 75, 16.5f, 2).Wildlife("goat", 110, 6, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 12 — the grain fleet. Three ships, a beacon to light arrows at, a wind off the land.</summary>
        public static MissionDef TheCornLaws()
        {
            var m = new MissionBuilder("The Corn Laws", MissionType.Siege)
                .Summary("The grain fleet feeds the mob in the Champion's name. Three ships, one beacon, and a wind off the land.")
                .Size(160, 56).Archer(8, 26).Quiver(5).Time(TimeOfDay.Dusk).Wind(4, 0)
                .Brief("client", "The grain fleet is in. Three ships, contracted to the Champion's patrons, whose generosity with the dole is the whole of their popularity.")
                .Brief("client", "Were the fleet to burn at its moorings, the mob would go hungry, and a hungry mob reconsiders its darlings.")
                .Brief("hero", "That's a great many people's dinner.")
                .Brief("client", "I have a warehouse, quite full, which I shall open tomorrow with visible reluctance.")
                .Outro("hero", "Three ships gone. He opened the warehouse before the smoke cleared. The sign had been painted for a week.")
                .Hint("The beacon lights your arrows and the wind off the land carries them. The far ship moves; allow for both.");

            m.Ground(Mat.Stone, -10, 26, 14, 26, 14, 8, 30, 8, 30, 1, 170, 1);
            m.Water(30, 1, 170, 5.8f);

            // The beacon on the quay: one flame on the flat line, one on the lobbed line.
            m.Backdrop(Mat.Stone, 21, 8, 21, 35, 23, 35, 23, 8);
            m.Prop("torch", 22, 23);
            m.Prop("torch", 22, 35);

            // First ship, moored at the quay.
            var first = m.Box(Mat.Wood, 45, 6, 14f, 2.6f).Static().Objective().Flammable().Hp(60);
            m.Backdrop(Mat.Wood, 44.7f, 8.6f, 44.7f, 20, 45.3f, 20, 45.3f, 8.6f);
            m.Prop("awning", 45, 17);
            m.Prop("sack", 43, first.Top);
            m.Prop("sack", 44.1f, first.Top);
            m.Prop("oil_amphora", 50.4f, first.Top);
            m.Prop("oil_amphora", 51.1f, first.Top);
            m.Guard("rom_legionary", 40, first.Top).Shield();
            m.Guard("rom_auxiliary", 47.5f, first.Top);

            // A fisherman who has picked a poor evening for it.
            var boat = m.Box(Mat.Wood, 59, 6, 5f, 1.2f).Unbreakable().Path(1.2f, LoopMode.PingPong, 67, 6.6f).Dwell(2f);
            m.Civilian("rom_citizen", 59, 7.2f).On(boat).Bark("They were biting, till you lot turned up.");

            // Second ship, at anchor. Lamp oil amidships, a stern lantern, and something at the masthead.
            var second = m.Box(Mat.Wood, 81, 6, 14f, 2.6f).Static().Objective().Flammable().Hp(60);
            m.Backdrop(Mat.Wood, 80.7f, 8.6f, 80.7f, 22, 81.3f, 22, 81.3f, 8.6f);
            m.Prop("awning", 81, 18);
            m.Prop("oil_amphora", 78.4f, second.Top);
            m.Prop("oil_amphora", 79.1f, second.Top);
            m.Prop("crate", 83, second.Top);
            m.Prop("crate", 84.1f, second.Top);
            m.Prop("torch", 87.4f, 9.6f);
            m.Guard("rom_legionary", 76, second.Top).Shield();
            m.Guard("rom_auxiliary", 85.6f, second.Top);

            // Third ship, standing off and on at the edge of a wind-carried shot.
            var third = m.Box(Mat.Wood, 106, 6, 14f, 2.6f).Objective().Flammable().Hp(60).Path(2f, LoopMode.PingPong, 116, 7.3f).Dwell(1.5f);
            m.Prop("sack", 103, third.Top).On(third);
            m.Prop("sack", 104.1f, third.Top).On(third);
            m.Prop("oil_amphora", 108, third.Top).On(third);
            m.Prop("oil_amphora", 108.7f, third.Top).On(third);
            m.Prop("awning", 106, 17).On(third);
            m.Guard("rom_auxiliary", 110.5f, third.Top).On(third).Bark("Why is the harbour on fire?");

            m.Focus(60, 34);
            m.Boost(70, 38);
            m.Coins(30, 30, 44, 34, 4);
            m.Coins(88, 28, 98, 20, 4);
            m.Relic(81, 24);

            m.Decor("rope_coil", 28, 8).Decor("market_cart", 18, 8, 0.9f, -1).Decor("eagle_standard", 12, 26).Decor("laurel_banner", 22, 26, 1f, -1)
             .Decor("torch_stand", 26, 8).Decor("bust", 2, 26).Decor("rope_coil", 16, 8).Decor("arch", 6, 26, 0.9f, -2);
            m.Wildlife("seagull", 60, 40, 5).Wildlife("seagull", 120, 30, 4).Wildlife("seagull", 26, 9, 2);

            m.Optional(OptKind.Distance, 110).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }
    }
}
