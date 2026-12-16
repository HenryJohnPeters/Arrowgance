using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Roman missions 1–5: one signature mechanic each (wedged columns, lamp oil, loose bronzes,
    /// a lion and a millstone, a cage over deep water). Mission 5 awards the Pilum Tip.
    /// </summary>
    public static class RomanActOne
    {
        /// <summary>Mission 1 — a portico bay roofed by one lintel on one tired column. Break the wedge.</summary>
        public static MissionDef PillarOfTheCommunity()
        {
            var m = new MissionBuilder("Pillar of the Community", MissionType.Assassination)
                .Summary("A moneylender keeps office under a portico held up by one tired column and one timber wedge.")
                .Size(110, 40).Archer(8, 6).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Ponderus the moneylender holds certain notes of mine, the existence of which I dispute, in a portico I have never visited.")
                .Brief("hero", "You want him shot.")
                .Brief("client", "I want nothing. Were a column to fail, however, as columns here regrettably do, I should be saddened at a considerable distance.")
                .Brief("hero", "There's a timber wedge under the near one. That isn't a repair. That's a suggestion.")
                .Outro("hero", "Wedge out, column over, roof down. They build beautifully here. Not deeply, but beautifully.")
                .Hint("Tired columns are propped with a timber wedge. Break the wedge and the column topples that way.");

            m.Ground(Mat.Stone, -10, 6, 30, 6, 34, 7, 120, 7);
            m.Block(Mat.Stone, 44, 7, 45.2f, 11.5f);                 // precinct wall: no flat shots at the wedge

            // The banking portico: one bay, sealed by the column in front and a blind wall behind.
            float cap = RomanKit.WedgedColumn(m, 62, 7, 3, -1);      // 13.3
            // The lintel rides on a builders' roller left over the wedge side of the capital: no
            // grip to pin the column upright, and its weight leans the column towards the wedge.
            m.Ball(Mat.Stone, 61.6f, cap, 0.3f).Heavy().Unbreakable();
            float top = cap + 0.6f;
            m.Block(Mat.Stone, 67, 7, 68.4f, top);                   // blind back wall: no way in but down
            RomanKit.Lintel(m, 61.2f, 67.35f, top);         // barely on the wall: it slides off when the column goes
            RomanKit.Bronze(m, 65, top + 0.6f);
            m.Block(Mat.Stone, 90, 7, 91.2f, 14);                    // far wall of the back court
            m.Backdrop(Mat.Stone, 62.5f, 7, 62.5f, top, 67, top, 67, 7);

            // Lamp oil for the portico's night lamps, stacked where the sentry turns round.
            m.Prop("oil_amphora", 46f, 7);
            m.Prop("oil_amphora", 46.7f, 7);

            m.Target("rom_senator", 64f, 7).Patrol(63f, 64.4f).Bark("Interest is compounding as we speak.");   // pacing his counter
            m.Guard("rom_legionary", 53, 7).Patrol(47, 59).Shield();
            m.Guard("rom_gladiator", 80, 7).Sentry();
            m.Civilian("rom_citizen", 39, 7).Patrol(36, 42);

            m.Prop("amphora", 69.5f, 7);
            m.Prop("amphora", 70.3f, 7);
            m.Prop("crate", 84, 7);
            m.Prop("crate", 85.1f, 7);
            m.Prop("brazier", 76, 7);

            m.Focus(77, 19);
            m.Coins(58, 19, 73, 20, 4);
            m.Coins(84, 12, 76, 9, 3);
            m.Relic(87.5f, 8.6f);

            m.Decor("arch", 22, 6, 1.1f, -2).Decor("fountain", 51, 7, 1f, -1).Decor("bust", 70, 7, 1f, -1).Decor("laurel_banner", 67.7f, 13.9f, 1f, -1)
             .Decor("cypress", 14, 6, 1.1f, -2).Decor("cypress", 96, 7, 1.2f, -2).Decor("market_cart", 30.5f, 6.3f, 1f, -1).Decor("mosaic", 64.8f, 9.5f, 1f, -2)
             .Decor("torch_stand", 60.6f, 7).Decor("eagle_standard", 46.2f, 7);
            m.Wildlife("dove", 66, 17, 3).Wildlife("dove", 26, 6, 2);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.ArrowsAtMost, 1);
            return m.Build();
        }

        /// <summary>Mission 2 — lamp oil. Three stores to burn: one in the open, one down a smoke hole, one far off.</summary>
        public static MissionDef MidnightOil()
        {
            var m = new MissionBuilder("Midnight Oil", MissionType.Sabotage)
                .Summary("Unctus holds the lamp-oil contract Cautus wanted. Three stores of it are about to become one large lamp.")
                .Size(110, 46).Archer(8, 20).Quiver(4).Time(TimeOfDay.Night)
                .Brief("client", "Aulus Unctus supplies lamp oil to half the city, under a contract awarded by a process in which I took no part and lost.")
                .Brief("client", "Should his press, his vat and his cart each meet a naked flame tonight, the market would, I imagine, reopen.")
                .Brief("hero", "Oil in clay jars, beside a brazier, under a cloth awning. Somebody has done most of this for me.")
                .Outro("hero", "Three fires in one street. The public fountains had them out before I'd finished admiring the fountains.")
                .Hint("Oil amphorae burst into flame when struck. An arrow that flies through a torch carries the fire with it.");

            m.Ground(-10, 6, 120, 6);
            // The archer's perch: a balcony with an open arcade underneath (the relic is under his own feet).
            m.Block(Mat.Stone, -10, 6, 4, 20);
            m.Platform(Mat.Stone, 4, 16, 20, 1f);
            m.Block(Mat.Stone, 30, 6, 31, 9.5f);                     // yard wall
            m.Prop("torch", 30.5f, 9.5f);

            // Store one: the press, in the open, with its night's oil beside it.
            m.Box(Mat.Wood, 42, 6, 2.4f, 2.2f).Objective().Flammable().Hp(40);
            m.Prop("oil_amphora", 44f, 6);
            m.Prop("oil_amphora", 44.8f, 6);
            m.Prop("oil_amphora", 45.6f, 6);
            m.Prop("awning", 42, 9.4f);
            m.Prop("awning", 45.4f, 9.4f);
            m.Prop("brazier", 47.4f, 6);
            m.Civilian("rom_citizen", 53, 6).Patrol(51, 56).Bark("I only stir it. I don't own it.");

            // Store two: the vat shed. Sealed front, smoke hole in the roof with torches under it.
            m.Block(Mat.Stone, 58, 6, 59, 13);
            m.Block(Mat.Stone, 58, 12.3f, 64.5f, 13);
            m.Block(Mat.Stone, 67.5f, 12.3f, 82, 13);                // roof runs on as a porch over the cart
            m.Block(Mat.Stone, 73, 9, 74, 13);                       // back wall over the door
            m.Backdrop(Mat.Wood, 59, 6, 59, 12.3f, 73, 12.3f, 73, 6);
            m.Box(Mat.Wood, 70, 6, 2f, 2.6f).Objective().Flammable().Hp(40);
            m.Prop("oil_amphora", 68.4f, 6);
            m.Prop("oil_amphora", 71.6f, 6);
            m.Prop("oil_amphora", 72.3f, 6);
            m.Prop("torch", 65.3f, 10.4f);
            m.Prop("torch", 66.7f, 10.4f);
            m.Guard("rom_auxiliary", 62, 6).Sleep();
            m.Prop("sack", 60.2f, 6);
            m.Prop("sack", 60.4f, 6.8f);

            // Store three: the delivery cart under the porch. Drop past the porch edge and hook back in.
            var cart = m.Box(Mat.Wood, 78, 6, 3f, 1.2f).Objective().Flammable().Hp(30);
            m.Prop("oil_amphora", 77.4f, cart.Top);
            m.Prop("oil_amphora", 78.6f, cart.Top);
            m.Guard("rom_legionary", 75.3f, 6).Sentry().Shield();

            m.Focus(74, 19);
            m.Coins(52, 24, 64, 17, 4);
            m.Coins(84, 16, 82.5f, 9.5f, 3);
            m.Coins(22, 13, 13, 9, 3);
            m.Relic(8, 8.2f);

            m.Decor("market_cart", 36, 6, 1f, -1).Decor("cypress", 55, 6, 1.1f, -2).Decor("torch_stand", 40.2f, 6).Decor("vine_trellis", 92, 6, 1f, -1)
             .Decor("bust", 12, 20, 1f, -1).Decor("laurel_banner", 58.5f, 13, 1f, -1).Decor("rope_coil", 81, 6).Decor("bush", 97, 6).Decor("arch", 103, 6, 1f, -2)
             .Decor("mosaic", 9, 10, 1f, -2);
            m.Wildlife("goat", 94, 6, 2).Wildlife("dove", 70, 13, 3);

            m.Optional(OptKind.ChainReaction, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 3 — the baths. A loose bronze over the target; a pool that eats low shots.</summary>
        public static MissionDef TakingTheWaters()
        {
            var m = new MissionBuilder("Taking the Waters", MissionType.Assassination)
                .Summary("Praetor Avaricius bathes beneath a bronze Neptune that the builders never quite finished fixing.")
                .Size(110, 40).Archer(8, 6).Quiver(4).Time(TimeOfDay.Interior)
                .Brief("client", "The Praetor Avaricius has opened an inquiry into my accounts, which is to say he reads them in the bath.")
                .Brief("hero", "Heated floors. A cold pool and a hot one. Water that arrives by itself. I'm sorry, you were describing a man.")
                .Brief("client", "I merely observe that the bronze above his couch was hung by the lowest bidder, a firm in which I hold no traceable interest.")
                .Brief("hero", "In at the door and over the pool, or in at the window. Neptune does the rest.")
                .Outro("hero", "Neptune came down on him from fourteen feet. The water stayed warm throughout. Remarkable people.")
                .Hint("Loose statues fall when struck. The pool swallows arrows, so keep yours out of it.");

            m.Ground(Mat.Stone, -10, 6, 36, 6, 36, 2.5f, 56, 2.5f, 56, 6, 120, 6);
            m.Water(36, 2.5f, 56, 5.5f);

            // Bath hall: door and high window in the front wall, partition with an arch, hot room beyond.
            m.Block(Mat.Stone, 24, 9.2f, 25.2f, 15.3f);
            m.Block(Mat.Stone, 24, 17.9f, 25.2f, 27.5f);
            m.Block(Mat.Stone, 24, 26, 92, 27.5f);
            m.Block(Mat.Stone, 72, 9.6f, 73.4f, 26);
            m.Block(Mat.Stone, 90.8f, 6, 92, 27.5f);
            m.Backdrop(Mat.Stone, 25.2f, 6, 25.2f, 26, 90.8f, 26, 90.8f, 6);
            m.Prop("glass_pane", 24.6f, 15.4f);

            // Neptune on his bracket, half over the edge, directly above the Praetor's couch.
            m.Block(Mat.Stone, 70.4f, 11.4f, 72, 12);
            RomanKit.LooseBronze(m, 70.4f, 12, -1);
            m.Target("rom_senator", 69.9f, 6).Sit().Bark("Put it on the public account.");

            // A second bronze still on its hoist over the bodyguard's beat.
            var hoisted = RomanKit.Bronze(m, 61, 15);
            m.Rope(61, 26, hoisted);
            m.Guard("rom_gladiator", 60, 6).Patrol(57.5f, 63);
            m.Civilian("rom_citizen", 65, 6).Busy().Bark("Towels are extra.");
            m.Guard("rom_auxiliary", 82, 6).Sit();

            m.Prop("brazier", 75.5f, 6);
            m.Prop("amphora", 88.5f, 6);
            m.Prop("amphora", 89.3f, 6);
            m.Prop("torch", 71.6f, 16);
            m.Prop("torch", 25.6f, 12);

            m.Focus(31, 9.5f);
            m.Coins(38, 10, 54, 12, 5);
            m.Coins(30, 18, 44, 20, 3);
            m.Relic(86.5f, 8);

            m.Decor("arch", 16, 6, 1f, -2).Decor("cypress", 12, 6, 1f, -2).Decor("mosaic", 46, 14, 1.4f, -2).Decor("mosaic", 82, 12, 1f, -2)
             .Decor("bust", 30, 6, 1f, -1).Decor("laurel_banner", 52, 20, 1f, -2).Decor("fountain", 66, 6, 0.8f, -2).Decor("torch_stand", 58.2f, 6)
             .Decor("laurel_banner", 34, 20, 1f, -2).Decor("bust", 78, 6, 1f, -1);
            m.Wildlife("dove", 40, 24, 3).Wildlife("dove", 18, 6, 2);

            m.Optional(OptKind.AllHostiles).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 4 — a lion on a vineyard terrace and a millstone at the top of the slope.</summary>
        public static MissionDef CatAmongTheDoves()
        {
            var m = new MissionBuilder("Cat Among the Doves", MissionType.Hunt)
                .Summary("An arena lion is loose in a colleague's vineyard. Nobody is to ask whose key opened the cage.")
                .Size(104, 44).Archer(8, 10).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "A lion, the property of the games, has by some oversight been mislaid in the vineyard of Senator Mollis.")
                .Brief("client", "It has eaten his steward. It was meant, that is, one gathers it was likely, to be more selective. Remove it before the keeper is asked questions.")
                .Brief("hero", "A lion takes three arrows or one millstone. There's a millstone at the top of that slope.")
                .Outro("hero", "Flattened among the vines. The doves were back before it stopped rolling. Nothing surprises a dove.")
                .Hint("Big animals shrug off a single arrow. Aim for the head, or find something heavy and uphill.");

            // Knoll, a gully (the relic's in it), the terrace, the press-house slope, the villa lawn.
            m.Ground(-10, 10, 14, 10, 19, 4, 25, 4, 28, 8, 58, 8, 72, 15, 114, 15);

            m.Target("rom_lion", 44, 8).Patrol(32, 52);
            m.Prop("boulder", 69, 13.7f).Precarious();                // the millstone: strike it and it rolls

            // Lamp oil by the vintner's brazier: a blast the lion has to be walking past.
            m.Prop("oil_amphora", 53.1f, 8);
            m.Prop("oil_amphora", 53.8f, 8);
            m.Prop("oil_amphora", 54.5f, 8);
            m.Prop("oil_amphora", 55.2f, 8);
            m.Prop("brazier", 56.4f, 8);
            m.Prop("brazier", 29.4f, 8);

            // The vintner has gone up the pergola and intends to stay there.
            m.Platform(Mat.Wood, 43.5f, 47.5f, 11.5f, 0.6f);
            m.Civilian("rom_citizen", 45.5f, 11.5f).Bark("It's had the steward. I'm staying up here.");

            // Villa garden wall and a gate pier on the lawn.
            m.Block(Mat.Stone, 84, 15, 85.2f, 20);
            m.Block(Mat.Stone, 84, 19.4f, 100, 20.4f);
            m.Block(Mat.Stone, 98.8f, 15, 100, 20);
            m.Civilian("rom_citizen", 92, 15).Sit();

            m.Focus(40, 21);
            m.Coins(54, 17, 66, 20, 4);
            m.Coins(30, 13, 38, 12, 3);
            m.Relic(22, 5.4f);

            m.Decor("vine_trellis", 45.5f, 8, 1.3f, -1).Decor("vine_trellis", 36, 8, 1f, -2).Decor("vine_trellis", 55, 8, 1f, -2).Decor("cypress", 76, 15, 1.2f, -2)
             .Decor("cypress", 101.5f, 15, 1.1f, -2).Decor("fountain", 92, 15, 1f, -2).Decor("bust", 80, 15).Decor("bush", 4, 10).Decor("market_cart", 36, 8, 0.9f, -2)
             .Decor("rock_small", 21, 4).Decor("grass_tuft", 62, 10);
            m.Wildlife("dove", 62, 12, 4).Wildlife("goat", 78, 15, 2).Wildlife("dove", 38, 9, 2);

            m.Optional(OptKind.Headshots, 1).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 5 — a caged witness hung over the harbour. Time the barge, or wind him back over the quay.</summary>
        public static MissionDef HungJury()
        {
            var m = new MissionBuilder("Hung Jury", MissionType.Rescue)
                .Summary("Cautus's alibi is locked in a cage over the harbour. Land him on the barge or the quay, not in the sea.")
                .Size(120, 46).Archer(8, 8).Quiver(4).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "My clerk Minutius, who can swear that I was elsewhere on eleven separate occasions, has been caged by the Champion's dockers and hung over the water.")
                .Brief("hero", "Cut the rope and he drowns.")
                .Brief("client", "A tragedy, chiefly evidential. A grain barge passes beneath, I am told, and a windlass lever on the quay runs the cage back inland.")
                .Brief("hero", "Barge or windlass. Either way he lands on something that isn't sea.")
                .Outro("hero", "The cage burst, he stood up and swore I was never here either. He's very good.")
                .Outro("client", "A smith owes me a favour. Try his heavier points: they pass through a breastplate and, I am assured, the breastplate behind it.")
                .Hint("A cage breaks open if it drops three metres onto something solid. Deep water keeps whatever falls in.");

            m.Ground(Mat.Stone, -10, 8, 46, 8, 46, 1, 100, 1, 100, 8, 130, 8);
            m.Water(46, 1, 100, 5.5f);
            m.Platform(Mat.Wood, 46, 55, 8, 0.5f);                    // pier; the relic is underneath it

            // Harbour crane: mast on the quay, jib out over the basin, a trolley the windlass hauls inland.
            // (The mast is painted behind the play plane: a solid one would wall the whole quay off.)
            m.Backdrop(Mat.Wood, 35, 8, 35, 24.6f, 36.2f, 24.6f, 36.2f, 8);
            m.Block(Mat.Wood, 35, 24, 72, 24.6f);
            var trolley = m.Box(Mat.Metal, 66, 23.2f, 2f, 0.8f).Path(3f, LoopMode.Once, 40, 23.6f).Stopped();
            var cage = m.Prop("cage", 66, 14);
            m.Rope(trolley, 66, 23.2f, cage, 66, cage.Top);
            m.Captive("rom_citizen", cage).Bark("I have it all in writing. Somewhere dry.");
            m.Lever(44, 8).Does(trolley, Verb.Start);

            // The grain barge, back and forth beneath the cage.
            var barge = m.Box(Mat.Wood, 80, 5.2f, 9f, 1.4f).Unbreakable().Path(2.5f, LoopMode.PingPong, 62, 5.9f).Dwell(1.5f);
            m.Guard("rom_auxiliary", 82.5f, 6.6f).On(barge);
            m.Prop("sack", 77.5f, 6.6f).On(barge);

            m.Guard("rom_legionary", 42.6f, 8).Sentry().Shield();
            m.Guard("rom_legionary", 39.5f, 8).Patrol(36.5f, 41.5f).Shield();
            m.Prop("oil_amphora", 36, 8);
            m.Prop("oil_amphora", 36.7f, 8);
            m.Prop("crate", 30, 8);
            m.Prop("crate", 31.1f, 8);
            m.Prop("crate", 30.5f, 9);
            m.Prop("barrel", 28.6f, 8);

            m.Focus(52, 21);
            m.Coins(54, 18, 63, 20, 4);
            m.Coins(58, 9, 52, 7, 3);
            m.Relic(50.5f, 6.6f);

            m.Decor("rope_coil", 45, 8).Decor("market_cart", 22, 8, 1f, -1).Decor("arch", 112, 8, 1.2f, -2).Decor("torch_stand", 102, 8)
             .Decor("eagle_standard", 106, 8).Decor("laurel_banner", 35.6f, 20, 1f, -1).Decor("rope_coil", 26, 8).Decor("cypress", 116, 8, 1f, -2);
            m.Wildlife("seagull", 70, 27, 4).Wildlife("seagull", 104, 9, 2).Wildlife("seagull", 50, 9, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.AllHostiles);
            return m.Build();
        }
    }
}
