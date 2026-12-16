using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Medieval missions 8–14: two mechanics at a time, moving parts, the first proper steering.
    /// Pemberton's list runs I to O; every name on it turns out to answer to Blackthorne.
    /// </summary>
    public static partial class MedievalMissions
    {
        /// <summary>
        /// Mission 8 — the first ambush. A tax party walks out of a castle, over a drawbridge and down
        /// the market road. Drop the bridge from the gatehouse lever, the portcullis on their heads,
        /// the toll-house powder or the loose stone in the road arch.
        /// </summary>
        public static MissionDef MoatPoint()
        {
            var m = new MissionBuilder("Moat Point", MissionType.Ambush)
                .Summary("Sir Ingram's collectors leave his castle at dusk with Pemberton's rents. They are not to reach the market road.")
                .Size(150, 46).Archer(10, 12).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "Sir Ingram collects rents in my villages and calls it protection. Three of his men walk the takings to market tonight.")
                .Brief("hero", "Walk?")
                .Brief("client", "He sold the horses. Blackthorne's advice, I'm told. Everyone round here seems to take Blackthorne's advice.")
                .Brief("hero", "A drawbridge on a chain, a lever on the gatehouse, a portcullis on a rope. It's less an ambush than a choice.")
                .Outro("hero", "Sir Ingram's rents never reached the road. Pemberton asked whether a moat can be dragged. It can. Not by me.")
                .Hint("They run once alarmed. The gatehouse lever drops the drawbridge; the portcullis inside the gate hangs on plain rope.");

            m.Ground(-10, 12, 24, 12, 30, 8, 66, 8, 66, 2, 80.3f, 2, 80.3f, 8, 160, 8);

            // Ingram's castle: a corner tower, a courtyard, and the gatehouse over the moat.
            m.Block(Mat.Stone, 34, 8, 38, 19);
            m.Block(Mat.Stone, 34, 19, 35, 20.4f);
            m.Block(Mat.Stone, 37, 19, 38, 20.4f);
            m.Backdrop(Mat.Stone, 38, 8, 38, 16, 60, 16, 60, 8);
            m.Block(Mat.Stone, 60, 12.8f, 66, 20);                 // gatehouse over the gate passage
            m.Block(Mat.Stone, 60, 20, 61, 22.4f);                 // merlon in front of the lever
            m.Block(Mat.Stone, 65.2f, 20, 66, 21.4f);
            m.Platform(Mat.Wood, 53, 60, 20, 0.4f);                // wall walk the portcullis hangs from

            // Big idea: the drawbridge, held level by a chain only the lever (or a blast) can part.
            var bridge = m.Drawbridge(66, 8, 14.3f, 66.6f, 18.5f);
            m.Water(66, 2, 80.3f, 7);
            m.Lever(62.5f, 20).Does(bridge.rope, Verb.Break);
            // The inner portcullis, on ordinary rope, over the courtyard side of the passage.
            m.Hang("portcullis", 57.8f, 19.6f, 3.2f);

            // The party: they wait for the gate, then walk to the market road.
            m.Target("med_noble", 50, 8).March(146, 4).Bark("Nobody said anything about archers. It was a walk.");
            m.Target("med_guard", 53, 8).March(146, 4);
            m.Target("med_guard", 47, 8).March(146, 4).Bark("Run! Mind the rents!");
            m.Guard("med_archer", 36, 19);
            m.Guard("med_guard", 64.2f, 20).Sentry();

            // The toll house straddles the road, with the quarry powder in the loft.
            m.Block(Mat.Wood, 100, 10.5f, 108, 11);
            m.Block(Mat.Wood, 100, 13.2f, 100.5f, 14);
            m.Block(Mat.Wood, 99.6f, 14, 108.4f, 14.5f);
            m.Block(Mat.Wood, 107.5f, 11, 108, 14);
            m.Backdrop(Mat.Wood, 100, 8, 100, 10.5f, 108, 10.5f, 108, 8);
            m.Prop("powder_keg", 102.6f, 11).Explosive(5.5f);
            m.Prop("powder_keg", 103.6f, 11).Explosive(5.5f);
            m.Prop("powder_keg", 104.6f, 11).Explosive(5.5f);
            m.Guard("med_guard", 106.2f, 11).Sit().Bark("Toll's closed. Toll's very closed.");
            m.Prop("torch", 100.25f, 11.6f);

            // The road arch, with one stone the mason never quite finished.
            m.Block(Mat.Stone, 117, 12, 125, 14);
            m.Backdrop(Mat.Stone, 117, 8, 117, 12, 118.5f, 12, 118.5f, 8);
            m.Backdrop(Mat.Stone, 123.5f, 8, 123.5f, 12, 125, 12, 125, 8);
            m.Prop("stone_block", 121, 10.8f).Precarious();

            m.Civilian("med_peasant", 90, 8).Busy();
            m.Civilian("med_monk", 138, 8).Patrol(132, 144).Bark("I'm only going to vespers.");

            m.Prop("hay_bale", 41, 8);
            m.Prop("barrel", 43, 8);
            m.Prop("crate", 84, 8);

            m.Focus(28, 20).Boost(42, 25);
            m.Coins(50, 26, 66, 22.5f, 4);                       // over the curtain towards the lever
            m.Coins(68, 11, 78, 11, 3);                          // along the drawbridge
            m.Boost(86, 18).Focus(96, 16);
            m.Relic(106.8f, 12.6f);                              // in the toll loft, behind the keeper

            m.Decor("banner", 63, 14, 1f, 1).Decor("castle_window", 36, 12, 1f, 1).Decor("well", 45, 8, 0.9f).Decor("cart", 88, 8, 1f, -1)
             .Decor("oak_tree", 18, 12, 1.1f, -2).Decor("oak_tree", 132, 8, 1.2f, -2).Decor("oak_tree", 146, 8, 1f, -2).Decor("shield_wall", 55, 10, 1f, -1)
             .Decor("tent", 92, 8, 0.9f, -2).Decor("grass_tuft", 112, 8).Decor("bush", 128, 8).Decor("rock_small", 82, 8);
            m.Wildlife("crow", 63, 23, 3).Wildlife("chicken", 42, 8, 3).Wildlife("rabbit", 114, 8, 2);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>
        /// Mission 9 — the mill. A water wheel turns behind the mill house. Light an arrow off the
        /// miller's torch and fly it in at the front door and out of the back, blow the weir powder on
        /// the tail ledge, or thread the flume to the sluice lever upstream.
        /// </summary>
        public static MissionDef RunOfTheMill()
        {
            var m = new MissionBuilder("Run of the Mill", MissionType.Sabotage)
                .Summary("Lord Jessop's mill grinds the whole valley's corn at a penny a sack. Pemberton charges tuppence. The wheel must stop.")
                .Size(160, 46).Archer(10, 10).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Jessop's mill grinds for a penny a sack. Mine charges tuppence and has done since my grandfather.")
                .Brief("hero", "So yours is the worse mill.")
                .Brief("client", "Mine is the traditional mill. Stop his wheel. Do not touch the miller; he is the only one in the valley who can mend mine.")
                .Brief("hero", "The wheel sits behind the mill house, out of sight. The house has a door at each end. That will do.")
                .Outro("hero", "Jessop's wheel has stopped, in several places. The miller watched it go and asked whether Pemberton was hiring.")
                .Hint("Fly through the torch inside the front door and keep going out of the back. The sluice lever upstream also ends the wheel.");

            m.Ground(-10, 10, 24, 10, 30, 6, 89, 6, 89, 1, 103, 1, 103, 6, 146, 6, 152, 10, 170, 10);

            // Mill house: doors front and back on both floors, a lean-to over the tail ledge.
            var floors = m.Building(Mat.Wood, 74, 88, 6, 2, 4f, false, false);
            m.Block(Mat.Wood, 88, 13.5f, 92, 14);
            m.Prop("torch", 76.2f, 7);

            // The objective: an undershot wheel on a motorised axle, over the tail race.
            var wheel = m.Ball(Mat.Wood, 94, 4.8f, 3.2f).Hp(50).Flammable().Objective();
            m.Hinge(wheel, 94, 8).Motor(-40);
            m.Water(89, 1, 103, 4.2f, 2);

            // Weir powder on the tail ledge, right against the wheel.
            m.Prop("powder_keg", 88.5f, 6);

            // The flume, carrying the leat in over the top of the wheel, and the sluice house upstream.
            m.Platform(Mat.Wood, 96, 138, 12, 0.4f);
            var flume = m.Water(96, 12, 138, 13);
            m.Box(Mat.Wood, 108, 6, 0.4f, 5.6f).Static();
            m.Box(Mat.Wood, 120, 6, 0.4f, 5.6f).Static();
            m.Box(Mat.Wood, 132, 6, 0.4f, 5.6f).Static();
            m.Block(Mat.Wood, 134, 8.6f, 134.6f, 10.2f);
            m.Block(Mat.Wood, 134, 10.2f, 142, 11.6f);
            m.Block(Mat.Wood, 141.4f, 6, 142, 10.2f);
            m.Backdrop(Mat.Wood, 134.6f, 6, 134.6f, 10.2f, 141.4f, 10.2f, 141.4f, 6);
            m.Lever(139.5f, 6).Does(wheel, Verb.Break).Does(flume, Verb.Disable);

            // Jessop's men, and the miller Pemberton wants kept.
            m.Guard("med_guard", 81, floors[0]).Patrol(76.5f, 85.5f).Bark("Nobody touches the wheel. Lord's orders. Blackthorne's orders, really.");
            m.Guard("med_guard", 52, 6).Patrol(40, 62);
            m.Guard("med_archer", 80, 14);
            m.Civilian("med_peasant", 82, floors[1]).Busy().Bark("Not the wheel! It's only just been greased!");

            m.Prop("sack", 78.2f, floors[1]);
            m.Prop("sack", 78.2f, floors[1] + 0.8f);
            m.Prop("sack", 85.4f, floors[0]);
            m.Prop("barrel", 70, 6);
            m.Prop("crate", 71.2f, 6);
            m.Prop("hay_bale", 58, 6);

            m.Focus(34, 15).Coins(44, 10, 58, 8, 3);                // low across the yard
            m.Boost(65, 7.6f);                                      // the run-up to the front door
            m.Coins(78, 7.4f, 88, 7.4f, 3);                         // through the torch and out the back
            m.Focus(96, 17).Boost(106, 9);                          // over the lean-to, under the flume
            m.Coins(112, 9, 130, 8, 3);
            m.Relic(86.4f, 12.4f);                                  // up in the loft, behind the miller

            m.Decor("oak_tree", 18, 10, 1.1f, -2).Decor("oak_tree", 158, 10, 1.2f, -2).Decor("cart", 64, 6, 1f, -1).Decor("well", 40, 6, 0.9f, -1)
             .Decor("rope_coil", 89.5f, 6, 0.8f).Decor("banner", 74.3f, 9.6f, 0.8f, 1).Decor("bush", 28, 7.5f).Decor("grass_tuft", 116, 6)
             .Decor("rock_small", 126, 6).Decor("bush", 146, 6.5f).Decor("castle_window", 81, 11, 0.7f, -2).Decor("grass_tuft", 162, 10);
            m.Wildlife("chicken", 60, 6, 4).Wildlife("crow", 118, 15, 3).Wildlife("rabbit", 20, 10, 2);

            m.Optional(OptKind.SpareGuards).Optional(OptKind.ArrowsAtMost, 1);
            return m.Build();
        }

        /// <summary>
        /// Mission 10 — a hanging on a clock. Three poachers on a scaffold; the hangman stands on his
        /// own drop, the sheriff on his balcony, a knight under a goods hoist beside a hay cart.
        /// </summary>
        public static MissionDef GallowsHumour()
        {
            var m = new MissionBuilder("Gallows Humour", MissionType.Rescue)
                .Summary("Three of Pemberton's poachers hang at the bell in Kettering square. Their captors must go before it rings.")
                .Size(150, 46).Archer(10, 14).Quiver(5).Time(TimeOfDay.Dawn).TimeLimit(55)
                .Brief("client", "Sheriff Kettle means to hang three of my tenants for poaching. In my woods. Which is my privilege, not his.")
                .Brief("hero", "So they were poaching for you.")
                .Brief("client", "They were poaching near me. The hanging is at the bell. Kettle, his hangman and that tin knight of his.")
                .Brief("hero", "The hangman stands on his own trapdoor. Some men simply ask for it.")
                .Outro("hero", "Three poachers walked off the scaffold and straight back to Pemberton's woods. The sheriff's post is vacant.")
                .Hint("The poachers are freed when all three captors are down. The hangman's lever is at the foot of the scaffold. Mind the poachers.");

            m.Ground(-10, 14, 22, 14, 28, 7, 160, 7);

            // Church tower: a lit belfry over a solid base, with a spire on top.
            m.Block(Mat.Stone, 40, 7, 46, 18);
            m.Block(Mat.Stone, 42.7f, 18, 43.3f, 21.5f);           // belfry pier; open on both sides
            m.Block(Mat.Stone, 39.6f, 21.5f, 46.4f, 22.4f);
            m.Solid(Mat.Stone, 39.6f, 22.4f, 43, 25.6f, 46.4f, 22.4f);
            m.Prop("torch", 41.6f, 18.4f);
            m.Guard("med_archer", 44.6f, 18).Bark("Bell's not for an hour. Who's shooting at the bell?");

            // The scaffold: three poachers, the hangman on a latched drop over a spike pit.
            m.Block(Mat.Wood, 66, 7, 76.6f, 10.5f);
            m.Block(Mat.Wood, 79.6f, 7, 80.4f, 10.5f);
            m.Prop("spikes", 78.1f, 7);
            var drop = m.Trapdoor(76.6f, 79.6f, 10.5f);
            m.Lever(81.6f, 7).Does(drop, Verb.Release);
            m.Hostage("med_peasant", 68.4f, 10.5f).Bark("I only took the one rabbit. Two. A brace.");
            m.Hostage("med_peasant", 70.6f, 10.5f);
            m.Hostage("med_peasant", 72.8f, 10.5f);
            m.Target("med_guard", 78.1f, 10.5f).Bark("Rope's paid for. Somebody's hanging.");

            // The crowd, at a respectful distance from everything.
            m.Civilian("med_peasant", 84, 7);
            m.Civilian("med_monk", 86.2f, 7).Sit();
            m.Civilian("med_peasant", 88.2f, 7).Bark("Is this the hanging? It's very lively for a hanging.");

            // Knight beside the hay cart, under the merchants' hoist.
            m.Target("med_knight", 95.4f, 7).Sentry().Bark("A sheriff's man fears nothing. Except perhaps that.");
            m.Prop("hay_bale", 93.4f, 7);
            m.Prop("hay_bale", 93.4f, 8);
            m.Block(Mat.Wood, 94.4f, 15.4f, 100, 16);
            m.Hang("stone_block", 95.4f, 15.4f, 1.6f);

            // Town hall: the sheriff upstairs, a man-at-arms at the door.
            var hall = m.Building(Mat.Stone, 100, 114, 7, 2, 4.5f);
            m.Target("med_noble", 107.5f, hall[1]).Bark("Ring the bell! Ring it early!");
            m.Guard("med_guard", 104, hall[0]).Patrol(101.5f, 112);
            m.Prop("barrel", 112.6f, hall[1]);
            m.Prop("crate", 111.4f, hall[0]);
            m.Prop("torch", 100.9f, hall[1] + 1.4f);

            m.Focus(30, 22).Boost(43, 28);
            m.Coins(50, 26, 68, 18, 4);                          // over the spire and down behind the scaffold
            m.Focus(84, 18).Coins(90, 14.5f, 99, 13, 3);         // towards the hoist rope and the hall door
            m.Relic(41.4f, 20.9f);                               // in the belfry, over the torch

            // The gallows frame (painted; the drop is the dangerous part).
            m.Backdrop(Mat.Wood, 67, 10.5f, 67, 15.6f, 67.5f, 15.6f, 67.5f, 10.5f);
            m.Backdrop(Mat.Wood, 67, 15.6f, 67, 16.1f, 74.4f, 16.1f, 74.4f, 15.6f);
            m.Decor("rope_coil", 70.6f, 15.1f, 0.7f, -1).Decor("banner", 107, 15, 1f, -1).Decor("castle_window", 110, 8, 0.8f, -2)
             .Decor("well", 120, 7, 0.9f, -1).Decor("cart", 126, 7, 1f, -1).Decor("oak_tree", 18, 14, 1.1f, -2).Decor("oak_tree", 140, 7, 1.2f, -2)
             .Decor("bush", 34, 7).Decor("grass_tuft", 60, 7).Decor("rope_coil", 82.6f, 7).Decor("shield_wall", 103, 12.5f, 0.8f, -1);
            m.Wildlife("crow", 72, 16, 4).Wildlife("chicken", 122, 7, 3).Wildlife("rabbit", 20, 14, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }

        /// <summary>
        /// Mission 11 — a tournament. Sir Lucan watches from a two-storey timber stand with the
        /// armourers' racks underneath. The canopy keeps lobs off; come in flat over the palisade
        /// and take out an upright, or light the stand from the herald's torch.
        /// </summary>
        public static MissionDef ListsAndGrievances()
        {
            var m = new MissionBuilder("Lists and Grievances", MissionType.Assassination)
                .Summary("Sir Lucan presides over Lacey Tourney in full plate, beneath a canopy, above the armourers' racks.")
                .Size(150, 46).Archer(10, 12).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Sir Lucan unhorsed my nephew at Lacey last spring and kept the horse. It is the principle. It was also a good horse.")
                .Brief("hero", "He'll be in armour.")
                .Brief("client", "He is always in armour. He sits in the judges' stand all day and scores other men's misfortunes.")
                .Brief("hero", "The stand is two floors of timber on four posts, with the polearm racks parked underneath. Somebody should have a word.")
                .Outro("hero", "The judges' stand came down on the judging. Sir Lucan has been scored. The horse is on its way to Pemberton.")
                .Hint("Arrows glance off plate. The canopy stops lobs: come in low over the palisade and take a post, or light an arrow at the herald's torch.");

            m.Ground(-10, 12, 22, 12, 28, 8, 160, 8);

            // The tilt and the jousters waiting their turn.
            m.Backdrop(Mat.Wood, 37, 8, 37, 9.4f, 63, 9.4f, 63, 8);
            m.Guard("med_knight", 40, 8).Patrol(38, 48);
            m.Guard("med_knight", 58, 8).Patrol(52, 62);

            // Herald's torch on its pole.
            m.Block(Mat.Wood, 64.8f, 8, 65.2f, 15);
            m.Prop("torch", 65, 15);

            // The crowd, packed behind the palisade.
            m.Block(Mat.Wood, 71.6f, 8, 72.4f, 13.6f);
            m.Civilian("med_peasant", 67.5f, 8).Bark("Is that part of it? Is that a new event?");
            m.Civilian("med_monk", 69.4f, 8).Sit();

            // The judges' stand: two floors on uprights, canopy over the top, racks beneath.
            var stand = Tower(m, 82, 8, 8, 2);
            m.Block(Mat.Wood, 76.4f, 18.2f, 87.6f, 18.8f);
            m.Backdrop(Mat.Wood, 87, stand[1], 87, 18.2f, 87.6f, 18.2f, 87.6f, stand[1]);
            m.Prop("weapon_rack", 80.4f, 8);
            m.Prop("weapon_rack", 83.6f, 8);
            m.Target("med_knight", 82, stand[1]).Bark("Point deducted for that. Several points.");
            m.Guard("med_noble", 80, stand[0]).Bark("Points to the archer! No! Guards!");
            m.Prop("hay_bale", 84.6f, stand[1]);

            // The armourers' lines and the pavilions beyond.
            m.Guard("med_guard", 98, 8).Patrol(92, 104);
            m.Prop("barrel", 108, 8);
            m.Prop("crate", 109.2f, 8);
            m.Prop("crate", 109.2f, 9);
            m.Prop("powder_keg", 110.4f, 8);
            m.Civilian("med_peasant", 120, 8).Busy();

            m.Focus(30, 18).Coins(40, 19, 60, 15.5f, 4);          // flat and low, past the torch
            m.Coins(70, 15, 76, 12.4f, 3);                        // over the palisade and under the canopy
            m.Boost(96, 20).Focus(108, 16);
            m.Relic(86.8f, 19.8f);                                // on top of the canopy, at the back

            m.Decor("tent", 100, 8, 1.1f, -2).Decor("tent", 118, 8, 1f, -2).Decor("tent", 134, 8, 1.2f, -2).Decor("banner", 82, 15, 1f, -1)
             .Decor("banner", 50, 9.2f, 0.9f, -2).Decor("shield_wall", 76.8f, 15.4f, 0.8f, 1).Decor("oak_tree", 16, 12, 1.1f, -2).Decor("oak_tree", 146, 8, 1.2f, -2)
             .Decor("cart", 126, 8, 1f, -1).Decor("grass_tuft", 32, 8).Decor("bush", 140, 8).Decor("throne", 84.2f, 11.3f, 0.6f, -1);
            m.Wildlife("crow", 82, 21, 3).Wildlife("chicken", 112, 8, 3).Wildlife("rabbit", 24, 12, 2);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.SpareGuards);
            return m.Build();
        }
    }
}
