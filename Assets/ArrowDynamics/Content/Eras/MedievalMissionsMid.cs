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
            m.Prop("crate", 39.4f, 8);                          // in the courtyard corner, off the road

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

        /// <summary>
        /// Mission 12 — a stone castle under siege. Burn the two timber hoardings and the gate. The gate
        /// hides behind a lowered portcullis: dive down the murder hole, or lob into the bailey and come
        /// back through the inner arch. A headwind blows over the battlements.
        /// </summary>
        public static MissionDef SiegeMentality()
        {
            var m = new MissionBuilder("Siege Mentality", MissionType.Siege)
                .Summary("Pemberton's levies have sat outside Castle Mortlake for a month. Burn its hoardings and its gate so they can go home.")
                .Size(150, 50).Archer(14, 10).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "My levies have been outside Mortlake since Lady Day. They have eaten the siege rations and most of the siege engine.")
                .Brief("hero", "The engine's still there. Nobody to work it.")
                .Brief("client", "The engineer went home. Lady Mortlake has hung timber galleries on her towers and dropped her portcullis. She calls it a lock-in.")
                .Brief("hero", "Two hoardings and a gate. The wind comes off the battlements and the gate is behind iron. There is a hole in the gatehouse roof for pouring things on visitors.")
                .Outro("hero", "The hoardings went up and the gate came down. Lady Mortlake has surrendered to Pemberton and asked who Blackthorne should send the bill to.")
                .Hint("Light arrows at the camp torch. The wind over the walls pushes back. The gate: down the murder hole, or round through the bailey.");

            m.Ground(-10, 10, 34, 10, 40, 6, 62, 6, 62, 1, 73.6f, 1, 73.6f, 6, 160, 6);
            m.Water(62, 1, 73.6f, 4.5f);
            m.Platform(Mat.Wood, 61.6f, 74, 6, 0.5f);                      // the bridge over the moat

            // Pemberton's camp: a torch on a pole, and the abandoned catapult.
            m.Block(Mat.Wood, 19.8f, 10, 20.2f, 12.6f);
            m.Prop("torch", 20, 12.6f);
            var arm = m.Catapult(30, 10, true, out var shot);
            m.Lever(32.6f, 10).Does(arm, Verb.Release);

            // Gatehouse: portcullis down, murder hole, the defenders' oil, and the gate.
            m.Block(Mat.Stone, 74, 11, 77.4f, 22);
            m.Block(Mat.Stone, 79.4f, 11, 84, 22);
            m.Block(Mat.Stone, 74, 22, 74.8f, 23.2f);
            m.Prop("portcullis", 75.7f, 6);
            m.Prop("cauldron", 78.4f, 6);
            m.Prop("gate", 81.4f, 6).Hp(60);
            m.Box(Mat.Wood, 81.7f, 22, 4.6f, 2.6f).Static().Flammable().Hp(45).Objective();
            m.Prop("powder_keg", 82.6f, 24.6f);
            m.Guard("med_archer", 76, 22).Bark("Lady says it's a lock-in. Nobody in, nobody out, nobody paid.");

            // The bailey.
            m.Guard("med_guard", 96, 6).Patrol(88, 104);
            m.Guard("med_knight", 106.5f, 6).Sentry();
            m.Civilian("med_peasant", 100, 6).Busy().Bark("I just do the stables. Nobody besieges the stables.");
            m.Prop("hay_bale", 91.6f, 6);
            m.Prop("hay_bale", 91.6f, 7);
            m.Prop("barrel", 93.4f, 6);
            m.Prop("torch", 109.6f, 9.6f);

            // The keep, with the second hoarding and the second keg.
            m.Block(Mat.Stone, 110, 6, 118, 24);
            m.Box(Mat.Wood, 114, 24, 9, 2.6f).Static().Flammable().Hp(45).Objective();
            m.Prop("powder_keg", 115.6f, 26.6f);
            m.Guard("med_archer", 112, 26.6f);

            // The wind off the battlements.
            m.Wind(68, 23, 130, 36, -8, 0);

            m.Focus(40, 18).Boost(46, 28);
            m.Coins(56, 26, 70, 30, 3);                                    // up over the gatehouse
            m.Coins(78.4f, 30, 78.4f, 23.5f, 3);                           // straight down the murder hole
            m.Focus(94, 18).Coins(90, 14, 86, 9, 3);                       // or round through the bailey
            m.Relic(78.4f, 16);                                            // halfway down the murder hole

            m.Decor("tent", 8, 10, 1f, -2).Decor("banner", 24, 10, 1f, -1).Decor("cart", 38, 8.6f, 1f, -2).Decor("castle_window", 114, 15, 1f, 1)
             .Decor("banner", 81, 13.5f, 1f, 1).Decor("shield_wall", 75.4f, 16, 1f, 1).Decor("well", 102, 6, 0.9f, -1).Decor("oak_tree", 128, 6, 1.2f, -2)
             .Decor("oak_tree", 140, 6, 1.1f, -2).Decor("grass_tuft", 50, 6).Decor("rope_coil", 26, 10).Decor("bush", 122, 6);
            m.Wildlife("crow", 114, 30, 4).Wildlife("chicken", 96, 6, 3).Wildlife("rabbit", 44, 6, 2);

            m.Optional(OptKind.StandardOnly).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>
        /// Mission 13 — Blackthorne's engineers are building a siege tower for Pemberton's walls.
        /// Destroy the ram underneath and the fighting deck on top: light the hay off the forge, or
        /// blow the powder by the ram and drop the crane's stone on the deck.
        /// </summary>
        public static MissionDef PlanningPermission()
        {
            var m = new MissionBuilder("Planning Permission", MissionType.Sabotage)
                .Summary("Blackthorne's engineers are building a siege tower with Pemberton's name on it. The ram and the top deck must go.")
                .Size(190, 52).Archer(12, 14).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "Master Nevill is building a siege tower in Nettle Bottom. He is under N. The tower, I am reliably told, is for me.")
                .Brief("hero", "Whose money?")
                .Brief("client", "Blackthorne's. Nevill could not afford the nails. Burn the ram and the fighting deck and the rest is firewood.")
                .Brief("hero", "A palisade, a forge under a shed, hay at the foot of the tower and a crane with a stone on it. They've done half my work.")
                .Outro("hero", "Nevill's tower is a pile of warm timber. He has written to Blackthorne for more nails. I gather the reply was short.")
                .Hint("The forge torch is under the shed roof: come over the palisade and drop in low. The powder sits beside the ram.");

            m.Ground(-10, 14, 24, 14, 30, 6, 58, 6, 64, 8, 200, 8);

            // Palisade and the forge shed.
            m.Block(Mat.Wood, 66.6f, 8, 67.4f, 15);
            m.Block(Mat.Wood, 72, 12, 82, 12.6f);
            m.Backdrop(Mat.Wood, 72, 8, 72, 12, 72.4f, 12, 72.4f, 8);
            m.Backdrop(Mat.Wood, 81.6f, 8, 81.6f, 12, 82, 12, 82, 8);
            m.Prop("torch", 77, 8);
            m.Guard("med_noble", 79.5f, 8).Bark("Mind the tower! It's on account!");

            // The tower: three floors on uprights, the ram beneath, hay at its foot.
            var deck = Tower(m, 100, 8, 6, 3);
            m.Box(Mat.Wood, 100, 8, 4.4f, 0.9f).Hp(40).Flammable().Objective();
            m.Prop("siege_tower_wall", 97.8f, deck[0]);
            m.Prop("siege_tower_wall", 97.8f, deck[1]);
            m.Prop("siege_tower_wall", 97.8f, deck[2]).Hp(30).Objective();
            m.Prop("hay_bale", 95.4f, 8);
            m.Prop("powder_keg", 103.8f, 8);
            m.Prop("powder_keg", 104.8f, 8);
            m.Guard("med_archer", 101, deck[2]).Bark("It's not finished! You can't attack it if it's not finished!");

            // The crane, with a block of ashlar slung over the fighting deck.
            m.Block(Mat.Wood, 109.6f, 8, 110.4f, 30);
            m.Block(Mat.Wood, 96, 30, 112, 30.6f);
            m.Hang("stone_block", 97.8f, 30, 2);

            // The carpenters, a safe distance down the yard.
            m.Civilian("med_peasant", 118, 8).Busy().Bark("We're on day rates. We don't care whose tower it is.");
            m.Civilian("med_peasant", 124, 8).Busy();
            m.Guard("med_guard", 136, 8).Patrol(128, 146);
            m.Prop("plank", 119.5f, 8);
            m.Prop("plank", 119.5f, 8.3f);
            m.Prop("beam", 126.5f, 8);
            m.Prop("crate", 130, 8);
            m.Prop("crate", 131.1f, 8);

            m.Focus(36, 20).Boost(42, 26);
            m.Coins(56, 22, 68, 17, 4);                                    // over the palisade
            m.Coins(71, 10.5f, 80, 9, 3);                                  // under the shed roof, through the torch
            m.Focus(90, 24).Coins(95, 28, 99, 28, 2);                      // up to the crane rope
            m.Relic(73.2f, 9.6f);                                          // in the corner of the forge shed

            m.Decor("tent", 140, 8, 1.1f, -2).Decor("tent", 152, 8, 1f, -2).Decor("banner", 146, 11, 1f, -1).Decor("cart", 114, 8, 1f, -1)
             .Decor("rope_coil", 108.6f, 8).Decor("oak_tree", 18, 14, 1.1f, -2).Decor("oak_tree", 166, 8, 1.2f, -2).Decor("bush", 48, 6)
             .Decor("grass_tuft", 60, 7).Decor("rock_small", 36, 6).Decor("shield_wall", 66, 10, 0.9f, 1).Decor("bones", 140, 8);
            m.Wildlife("crow", 104, 33, 4).Wildlife("rabbit", 44, 6, 2).Wildlife("chicken", 150, 8, 3);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>
        /// Mission 14 — two boars in Oxley Chase at night. The first crosses a pit trap (lever under
        /// a stone shelf) beneath a slung log; the second runs a ravine with a pile of logs held on the
        /// slope by one stake, under a footbridge that is losing its stones.
        /// </summary>
        public static MissionDef GoingWholeHog()
        {
            var m = new MissionBuilder("Going Whole Hog", MissionType.Hunt)
                .Summary("Lord Oxley hunts his two prize boars at dawn. Pemberton would like them dead by midnight, and not by Oxley.")
                .Size(210, 52).Archer(10, 16).Quiver(6).Time(TimeOfDay.Night)
                .Brief("client", "Oxley is under O. He is hunting tomorrow with Blackthorne as his guest. His two prize boars are the entertainment.")
                .Brief("hero", "And you'd like the entertainment cancelled.")
                .Brief("client", "I would like Oxley to spend a long morning making conversation with Blackthorne. That will do more damage than you could.")
                .Brief("hero", "His foresters have dug a pit, slung a log and stacked timber on the ravine side. It's a well-kept chase. Pity.")
                .Outro("hero", "Two boars, no hunt. Oxley's beaters were very decent about it. One asked if I'd seen his pig. I said I had.")
                .Hint("The pit lever hides under the stone shelf by the far oak. The log pile on the ravine slope stands on a single stake.");

            m.Ground(-10, 16, 24, 16, 30, 10, 57, 10, 57, 5, 62, 5, 62, 10, 92, 10, 96, 14, 100, 14, 120, 4, 150, 4, 158, 12, 220, 12);

            // Two great oaks over the clearing: their crowns keep lobs off.
            m.Block(Mat.Wood, 44, 10, 46, 21.5f);
            m.Solid(Mat.Wood, 36, 21, 40, 24.5f, 52, 26, 60, 24, 62, 21);
            m.Block(Mat.Wood, 84, 10, 86, 21.5f);
            m.Solid(Mat.Wood, 70, 21, 74, 24.5f, 86, 26, 94, 24, 92, 21);

            // The pit trap, latched shut, and its lever under a shelf of rock by the far oak.
            m.Prop("spikes", 58.4f, 5);
            m.Prop("spikes", 60.6f, 5);
            var pit = m.Trapdoor(57, 62, 10);
            m.Block(Mat.Stone, 76, 12.8f, 83.4f, 14);
            m.Lever(80.6f, 10).Does(pit, Verb.Release);
            // The slung log under the first oak.
            m.HangBox(Mat.Wood, 52, 21, 4.6f, 4, 0.9f).Heavy().Density(3f).Flammable();

            m.Target("med_boar", 68, 10).Patrol(50, 78).Bark("HRRNNK.");

            // The ravine: a log pile on a stake up the near slope, a footbridge shedding stones over the floor.
            m.Box(Mat.Wood, 106, 10.6f, 0.4f, 2.4f).Static().Hp(10).Flammable();
            // Placed where they settle (tools/Playtest settle): touching, the first against the stake.
            m.Ball(Mat.Wood, 105.2f, 11.47f, 0.6f).Heavy().Density(2.5f).Flammable();
            m.Ball(Mat.Wood, 104.13f, 12.01f, 0.6f).Heavy().Density(2.5f).Flammable();
            m.Ball(Mat.Wood, 103.07f, 12.55f, 0.6f).Heavy().Density(2.5f).Flammable();
            m.Block(Mat.Stone, 127, 13, 143, 14);
            m.Backdrop(Mat.Stone, 127, 4, 127, 13, 128.4f, 13, 128.4f, 4);
            m.Backdrop(Mat.Stone, 141.6f, 4, 141.6f, 13, 143, 13, 143, 4);
            m.Prop("stone_block", 132, 11.8f).Precarious();
            m.Prop("stone_block", 138, 11.8f).Precarious();
            m.Prop("torch", 127.7f, 14);

            m.Target("med_boar", 134, 4).Patrol(122, 146).Bark("SNRRK.");

            // Oxley's beaters, watching from the far rim, and his huntsman.
            m.Guard("med_archer", 162, 12).Bark("That's his lordship's pig! That's his lordship's other pig!");
            m.Civilian("med_peasant", 167, 12).Busy();
            m.Civilian("med_peasant", 170.5f, 12);
            m.Civilian("med_monk", 174, 12).Sit().Bark("I'm only here for the blessing of the hounds.");
            m.Prop("torch", 165, 12);

            m.Focus(34, 20).Coins(38, 17, 54, 14.5f, 4);                   // under the first crown
            m.Coins(64, 30, 66, 23, 3).Boost(66, 32);                      // down through the gap in the crowns
            m.Focus(98, 22).Boost(104, 25).Coins(112, 18, 126, 9, 4);      // over the rim, into the ravine
            m.Focus(150, 20);
            m.Relic(59.5f, 7.2f);                                          // down the pit, once it has opened

            m.Decor("oak_tree", 16, 16, 1.2f, -2).Decor("oak_tree", 110, 15, 1.3f, -2).Decor("oak_tree", 186, 12, 1.2f, -2).Decor("oak_tree", 202, 12, 1.1f, -2)
             .Decor("bush", 28, 11.5f).Decor("bush", 96, 14).Decor("bones", 66, 10).Decor("bones", 140, 4).Decor("rock_small", 118, 4.6f)
             .Decor("grass_tuft", 74, 10).Decor("rope_coil", 49, 10).Decor("cart", 180, 12, 1f, -1).Decor("tent", 194, 12, 1f, -2);
            m.Wildlife("crow", 50, 28, 3).Wildlife("rabbit", 90, 10, 2).Wildlife("crow", 150, 16, 2).Wildlife("rabbit", 160, 12, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
