using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Wild West missions 6–12: two mechanics at a time, and things that move. The bank, the
    /// trestle, the night train, the saloon, the mine, the stockyard and the ferry.
    /// </summary>
    internal static class WestMid
    {
        /// <summary>Mission 6 — the bank. A braced strongroom door and three heavies: the case for explosive arrows.</summary>
        public static MissionDef APersuasiveArgument()
        {
            var m = new MissionBuilder("A Persuasive Argument", MissionType.Siege)
                .Summary("Calloway's bank keeps half the county's deeds behind a braced strongroom door. Make a withdrawal.")
                .Size(160, 50).Archer(8, 9).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "The Pruitts' paper is held at the Calloway Territorial Bank. I want the strongroom open and the deed box in splinters.")
                .Brief("hero", "The door is braced with timber. Three men in stove plate are playing cards in front of it.")
                .Brief("client", "Hence the new stock. I call it the Persuader. It is an arrow with opinions.")
                .Brief("hero", "And if I prefer the plain sort?")
                .Brief("client", "Then there is dynamite on the clerk's desk and more under the card table. Mr Calloway's people are careless with inventory.")
                .Outro("hero", "The strongroom is open to the public. So, for a moment, was the roof.")
                .Outro("client", "Every deed in that box had Calloway's name on it. Every one. I shall need more arrows.")
                .Hint("The door takes several plain arrows or one explosion. The desk dynamite hides behind the counter: drop on it from the window.");

            m.Ground(-10, 9, 14, 9, 22, 6, 170, 6);

            // Calloway Territorial Bank: one tall hall, strongroom at the back.
            m.Block(Mat.Stone, 66, 6, 106, 7);                    // steps and floor
            m.Block(Mat.Stone, 70, 10.5f, 71, 13);                // front wall: door below, window above
            m.Block(Mat.Stone, 70, 15.4f, 71, 19.5f);
            m.Prop("glass_pane", 70.5f, 13);
            m.Block(Mat.Stone, 69, 19.5f, 106, 20.5f);            // roof
            m.Block(Mat.Stone, 105, 7, 106, 19.5f);               // back wall
            m.Block(Mat.Stone, 90, 10, 91, 19.5f);                // strongroom wall above its door
            m.Backdrop(Mat.Stone, 71, 7, 71, 19.5f, 105, 19.5f, 105, 7);

            // The door, its brace, and what it is protecting.
            m.Box(Mat.Wood, 90.5f, 7, 0.8f, 3).Static().Hp(20).Objective().Id("strongroom_door");
            m.Box(Mat.Wood, 89.6f, 7, 0.4f, 2.8f).Static().Hp(10);
            m.Box(Mat.Wood, 98, 7, 1.6f, 1.2f).Static().Hp(8).Objective().Id("deed_box");
            m.Prop("sack", 101, 7);
            m.Prop("sack", 102.1f, 7);
            m.Prop("sack", 101.5f, 7.8f);
            m.Prop("crate", 94, 7);

            // Banking hall: the card school round a dynamite crate, the counter, the clerk's desk.
            m.Prop("dynamite", 79, 7);
            m.Guard("west_heavy", 77.7f, 7).Sit().Bark("Boss said nobody gets past. Didn't mention arrows.");
            m.Guard("west_heavy", 81.9f, 7);                   // kibitzing, standing
            m.Guard("west_heavy", 80.3f, 7).Sit();
            m.Block(Mat.Wood, 85, 7, 85.6f, 8.4f);                // counter
            m.Prop("crate", 88.6f, 7);
            m.Prop("dynamite", 88.6f, 8);

            m.Guard("west_outlaw", 88, 20.5f).Patrol(74, 102).Bark("Hey! Robin Hood's robbin' the bank!");
            m.Block(Mat.Wood, 63, 16, 70, 16.5f);                 // sign bracket
            m.Hang("saloon_sign", 66, 16, 2);
            m.Civilian("west_miner", 120, 6).Patrol(114, 128);

            m.Coins(40, 17, 62, 15, 5);
            m.Focus(58, 12);
            m.Relic(102.5f, 16.5f);                               // high in the strongroom, above the loot

            m.Decor("hitching_post", 60, 6).Decor("wanted_poster", 71.8f, 9.6f).Decor("wanted_poster", 73, 9.2f).Decor("trough", 54, 6)
             .Decor("tumbleweed", 34, 6).Decor("barrel_cactus", 28, 6).Decor("windmill", 136, 6, 1.3f, -2).Decor("hitching_post", 112, 6)
             .Decor("cow_skull", 146, 6).Decor("rope_coil", 93, 7);
            m.Wildlife("vulture", 88, 23, 2).Wildlife("armadillo", 44, 6, 1).Wildlife("rattlesnake", 132, 6, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.AllHostiles);
            return m.Build();
        }

        /// <summary>Mission 7 — the trestle. Three timber bents in a windy gulch, each with the builders' dynamite still on it.</summary>
        public static MissionDef MindTheGap()
        {
            var m = new MissionBuilder("Mind the Gap", MissionType.Sabotage)
                .Summary("Calloway's new trestle crosses Rattlesnake Gulch on three timber bents. Three is too many.")
                .Size(190, 56).Archer(8, 30).Quiver(5).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "Calloway's railroad reaches my freight customers on Friday. It crosses Rattlesnake Gulch on a bridge his engineers describe as temporary.")
                .Brief("hero", "I can make it more temporary.")
                .Brief("client", "The first span is not laid, so you can get under it. The crew left dynamite on each bent. The gulch has winds: down, sideways, sideways and up.")
                .Brief("hero", "At home a bridge has a troll under it and that is the end of the engineering.")
                .Outro("hero", "The bridge is now two short piers and a view. The wind took my hat. I did not have a hat. Somebody's hat.")
                .Hint("Dive through the unfinished span. Each bent has dynamite on a shelf halfway up, and each stretch of gulch has its own wind.");

            m.Ground(-10, 30, 52, 30, 52, 6, 148, 6, 148, 29.4f, 152, 29.4f, 152, 30, 200, 30);
            m.Block(Mat.Stone, 139, 6, 142, 15);                  // fallen pillar near the far wall

            // Three bents (objectives) carrying three loose deck spans. The first span is not laid yet:
            // that gap is the way down into the gulch.
            float[] bx = { 77, 100, 123 };
            foreach (float x in bx)
                m.Box(Mat.Wood, x, 6, 2, 23.4f).Static().Hp(24).Flammable().Objective();
            m.Box(Mat.Wood, 88.5f, 29.4f, 22.8f, 0.6f).Unbreakable();
            m.Box(Mat.Wood, 111.5f, 29.4f, 22.8f, 0.6f).Unbreakable();
            m.Box(Mat.Wood, 137.45f, 29.4f, 28.7f, 0.6f).Unbreakable();

            // Blasting shelves: near side on the first and third bents, far side on the middle one.
            m.Platform(Mat.Wood, 74, 76, 17.2f);
            m.Prop("dynamite", 75.4f, 17.2f);
            m.Platform(Mat.Wood, 101, 103, 17.2f);
            m.Prop("dynamite", 101.6f, 17.2f);
            m.Platform(Mat.Wood, 120, 122, 17.2f);
            m.Prop("dynamite", 121.4f, 17.2f);
            m.Prop("tnt_barrel", 79.2f, 6);
            m.Prop("tnt_barrel", 124.9f, 6);

            // The gulch winds.
            m.Wind(52, 7.2f, 76, 29, 0, -8);
            m.Wind(78, 7.2f, 99, 29, 10, 0);
            m.Wind(101, 7.2f, 122, 29, -9, 0);
            m.Wind(124, 7.2f, 148, 29, 0, 12);
            m.Water(52, 5.2f, 148, 7.2f, 2);

            m.Guard("west_outlaw", 88, 30).Patrol(80, 98).Bark("Bridge is closed, friend. Bridge is real closed.");
            m.Guard("west_gunslinger", 112, 30).Patrol(103, 120);
            m.Guard("west_heavy", 162, 30);
            m.Civilian("west_miner", 30, 30).Sit().Bark("Thirty years prospectin' and I never seen a feller fish with a bow.");

            m.Coins(52, 27, 70, 19, 5);
            m.Boost(64, 21).Focus(92, 20).Focus(112, 14);
            m.Relic(145, 8.6f);                                   // on the gulch floor, behind the fallen pillar

            m.Decor("rail_signal", 44, 30).Decor("rail_signal", 156, 30).Decor("rock_small", 60, 7.2f).Decor("rock_small", 110, 7.2f)
             .Decor("bush", 20, 30).Decor("barrel_cactus", 36, 30).Decor("bones", 90, 7.2f).Decor("cow_skull", 132, 7.2f)
             .Decor("tumbleweed", 170, 30).Decor("bush", 180, 30).Decor("rope_coil", 48, 30);
            m.Wildlife("vulture", 100, 38, 4).Wildlife("rattlesnake", 66, 7, 2).Wildlife("armadillo", 174, 30, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 8 — the train. The payroll rolls towards the archer's tunnel; one pass.</summary>
        public static MissionDef NightMail()
        {
            var m = new MissionBuilder("Night Mail", MissionType.Ambush)
                .Summary("Calloway's payroll train passes beneath you once. The paymaster and his strongman ride the roofs.")
                .Size(220, 48).Archer(10, 20).Quiver(5).Time(TimeOfDay.Night).TimeLimit(36)
                .Brief("client", "The Calloway payroll comes through Mule Tunnel tonight. The paymaster rides the roof because he does not trust his own guards. Sensible man.")
                .Brief("hero", "It is a house on wheels, pulled by a kettle. Coming this way. Quickly.")
                .Brief("client", "Walking pace, on that grade. There is blasting powder on the flat wagon, a signal weight, a road bridge and the tunnel tank. Pick one.")
                .Brief("hero", "And when it reaches the tunnel?")
                .Brief("client", "Then I have paid for a man to watch a train.")
                .Outro("hero", "The payroll is late and the paymaster is later. The kettle went on without them. I am told this is normal.")
                .Hint("The train comes to you: let it. Dynamite on the flat wagon clears the roofs beside it; ropes and loose rocks wait along the line.");

            m.FlatGround(6);
            m.Block(Mat.Stone, -10, 11.6f, 22, 20);               // the bluff over Mule Tunnel; the bore runs beneath
            m.Backdrop(Mat.Stone, -10, 6, -10, 11.6f, 22, 11.6f, 22, 6);

            // The train: carriage, powder flat, two more carriages. Five metres a second, right to left, once.
            var c1 = WestKit.Car(m, 150, 6);
            var flat = WestKit.Flatcar(m, 159, 6);
            var c2 = WestKit.Car(m, 168, 6);
            var c3 = WestKit.Car(m, 177, 6);
            WestKit.Roll(5, LoopMode.Once, -164, c1, flat, c2, c3);

            m.Guard("west_outlaw", 147.5f, 9).On(c1);
            m.Target("west_gunslinger", 153.4f, 9).On(c1).Bark("Sir, you are aiming a vegetable at a locomotive.");
            m.Prop("crate", 155.8f, 7).On(flat);
            m.Prop("dynamite", 155.8f, 8).On(flat);
            m.Prop("tnt_barrel", 159, 7).Hp(5).On(flat);
            m.Prop("crate", 162.2f, 7).On(flat);
            m.Prop("dynamite", 162.2f, 8).On(flat);
            m.Target("west_heavy", 164.7f, 9).On(c2);
            m.Guard("west_bomber", 166.3f, 9).On(c2).Bark("Easy on the brakes! I'm delicate!");
            m.Guard("west_outlaw", 175, 9).On(c3);
            m.Guard("west_outlaw", 179.5f, 9).On(c3).Sit();

            // Along the line: signal gantry with its counterweight, then the road bridge and its loose corbels.
            m.Block(Mat.Wood, 124, 21, 136, 22);
            m.Backdrop(Mat.Wood, 124, 6, 124, 21, 125, 21, 125, 6);
            m.Backdrop(Mat.Wood, 135, 6, 135, 21, 136, 21, 136, 6);
            m.Hang("weight", 130, 21, 5.5f);
            m.Block(Mat.Stone, 84, 15.5f, 100, 16.5f);
            m.Backdrop(Mat.Stone, 84, 6, 84, 15.5f, 86, 15.5f, 86, 6);
            m.Backdrop(Mat.Stone, 98, 6, 98, 15.5f, 100, 15.5f, 100, 6);
            WestKit.LooseRock(m, 83, 15.6f);
            WestKit.LooseRock(m, 101, 15.6f);
            m.Civilian("west_miner", 92, 16.5f).Bark("I'm just here for the trains.");

            // The tunnel tank, on the lip of the bluff: last chance.
            WestKit.Tower(m, 20, 20);

            m.Coins(60, 12.5f, 76, 12.5f, 4);
            m.Focus(110, 18).Focus(48, 16);
            m.Relic(6, 9);                                        // inside the tunnel bore, back under the archer's feet

            m.Decor("rail_signal", 26, 6, 1f, 1).Decor("rail_signal", 140, 6).Decor("bush", 4, 20).Decor("rock_small", 14, 20)
             .Decor("barrel_cactus", 40, 6).Decor("tumbleweed", 66, 6).Decor("cow_skull", 112, 6).Decor("rock_small", 190, 6)
             .Decor("bush", 204, 6).Decor("windmill", 196, 6, 1.2f, -2);
            m.Wildlife("vulture", 92, 24, 2).Wildlife("armadillo", 56, 6, 1).Wildlife("rattlesnake", 34, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 9 — the saloon. A piano on a hoist, a bar made of whiskey, a book-keeper upstairs.</summary>
        public static MissionDef BarTab()
        {
            var m = new MissionBuilder("Bar Tab", MissionType.Assassination)
                .Summary("The Silver Spur fronts for Calloway's cards, muscle and book-keeping. Close all three accounts.")
                .Size(160, 48).Archer(8, 10).Quiver(4).Time(TimeOfDay.Night)
                .Brief("client", "The Silver Spur sells my whiskey at Calloway's prices. His card sharp, his chucker-out and his book-keeper are all in tonight.")
                .Brief("hero", "There is a piano hanging from the ceiling.")
                .Brief("client", "They are hoisting it to the gallery. They have been hoisting it since Tuesday. The card sharp sits beneath it because he believes in luck.")
                .Brief("hero", "I believe in rope. It is the same thing with the optimism taken out.")
                .Outro("hero", "All three accounts closed. The piano landed in tune, which is more than it managed on Tuesday.")
                .Hint("Go in by the window and fly high across the bar room: the piano rope is in your way, which is the idea.");

            m.Ground(-10, 6, 84, 6, 84, 2.4f, 92, 2.4f, 92, 6, 170, 6);
            m.Block(Mat.Wood, -4, 6, 14, 10);                     // the hotel porch roof the archer stands on

            // The Silver Spur in section: double-height bar room, gallery and back room on the right, cellar below.
            m.Block(Mat.Wood, 66, 6, 86.6f, 7);
            m.Block(Mat.Wood, 88.6f, 6, 124, 7);                  // floor, with a hatch between the two halves
            m.Block(Mat.Wood, 70, 9.8f, 71, 13);
            m.Block(Mat.Wood, 70, 15.4f, 71, 20.5f);
            m.Prop("glass_pane", 70.5f, 13);
            m.Block(Mat.Wood, 69, 20.5f, 121, 21.5f);
            m.Block(Mat.Wood, 120, 7, 121, 20.5f);
            m.Platform(Mat.Wood, 98, 120, 14, 1f);                // gallery
            m.Block(Mat.Wood, 107.5f, 16.6f, 108.1f, 20.5f);      // office partition
            m.Backdrop(Mat.Wood, 71, 7, 71, 20.5f, 120, 20.5f, 120, 7);

            // Outside: a man under the sign.
            m.Block(Mat.Wood, 63, 15, 70, 15.5f);
            m.Hang("saloon_sign", 67, 15, 2.2f);
            m.Guard("west_outlaw", 67, 7).Bark("We're full. 'Specially for archers.");

            // The bar: three barrels and a plank, a lamp over it, the chucker-out leaning on the end.
            m.Prop("whiskey_barrel", 78.6f, 7);
            m.Prop("whiskey_barrel", 79.6f, 7);
            m.Prop("whiskey_barrel", 80.6f, 7);
            m.Prop("plank", 79.6f, 8.2f);
            m.Hang("oil_lamp", 79.6f, 20.5f, 9.5f);
            m.Target("west_heavy", 77.5f, 7).Bark("You'll want to leave that at the door. And yourself.");

            // The card table, under the piano.
            m.Hang("piano", 91, 20.5f, 4);
            m.Target("west_gunslinger", 91, 7).Sit().Bark("Pair of arrows beats nothing, stranger.");
            m.Box(Mat.Wood, 93.2f, 7, 1.4f, 0.9f).Static().Hp(15);
            m.Civilian("west_miner", 103, 7).Sit();
            m.Civilian("west_miner", 105.5f, 7).Sit().Bark("Don't shoot the piano player. Oh. There ain't one.");
            m.Prop("barrel", 117, 7);
            m.Prop("crate", 118.4f, 7);

            // Upstairs: Dan on the gallery, the book-keeper in the office.
            m.Guard("west_bomber", 103, 14).Patrol(100, 110.5f);
            m.Target("west_outlaw", 112, 14).Sit().Bark("This is a place of business!");
            m.Prop("crate", 114.5f, 14);
            m.Prop("oil_lamp", 114.5f, 15);
            m.Prop("sack", 118, 14);

            // Cellar.
            m.Prop("whiskey_barrel", 85.6f, 2.4f);
            m.Prop("crate", 84.6f, 2.4f);

            m.Coins(40, 15, 64, 14.4f, 5);
            m.Focus(56, 16).Focus(84, 17.5f);
            m.Relic(90.4f, 3.6f);                                 // the cellar, down the hatch behind the bar

            m.Decor("saloon_doors", 70.5f, 7, 1f, 1).Decor("hitching_post", 60, 6).Decor("trough", 54, 6).Decor("wanted_poster", 72, 10.4f)
             .Decor("wanted_poster", 96, 9).Decor("tumbleweed", 30, 6).Decor("barrel_cactus", 22, 6).Decor("hitching_post", 130, 6)
             .Decor("windmill", 144, 6, 1.2f, -2).Decor("cow_skull", 137, 6).Decor("rope_coil", 100, 14);
            m.Wildlife("vulture", 96, 24, 2).Wildlife("armadillo", 40, 6, 1).Wildlife("rattlesnake", 134, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 10 — the mine. Down the incline to a gallery of pit props, an ore cart and three hostages.</summary>
        public static MissionDef DeepPockets()
        {
            var m = new MissionBuilder("Deep Pockets", MissionType.Rescue)
                .Summary("Three prospectors are held at the bottom of the Calloway No. 3. Their guards trust the roof. Don't.")
                .Size(200, 48).Archer(8, 20).Quiver(5).Time(TimeOfDay.Interior)
                .Brief("client", "Calloway has three independent prospectors down his Number Three, signing over their claims with a pistol for a pen. They are customers.")
                .Brief("hero", "It is a hole in a hill with men in it. I have besieged worse.")
                .Brief("client", "The roof is held up by pit props and habit. There is an ore cart tied at the top of the incline. And somebody has left dynamite beside the hostages, so do be tidy.")
                .Brief("hero", "Tidy. In a mine. With a man down there who is himself a bomb.")
                .Outro("hero", "Three prospectors, upright. They wanted to know if the bow was for sale. It is not. It will not even leave.")
                .Hint("Follow the incline down. One arrow knocks out a pit prop and the slab above follows; the cart rope and the lamps are worth a look.");

            // Hillside on the left, then the adit, the incline, and a long gallery. Tunnels are six metres high.
            m.Ground(-10, 20, 50, 20, 100, 8, 210, 8);
            m.Ceiling(50, 26, 100, 14, 122, 16, 142, 16, 142, 25, 148, 25, 148, 16, 210, 16);
            m.Block(Mat.Wood, 138, 8, 138.6f, 9.4f);              // buffer stop

            // Top of the incline: lamp, and the ore cart on its rope.
            m.Hang("oil_lamp", 58, 24.08f, 1);
            WestKit.CartOnSlope(m, 78, 13.28f, -13.5f, 75, 19.9f);
            m.Target("west_outlaw", 104, 8).Bark("Somethin' comin' down the shaft. Sounds like... whistlin'?");

            // First set: the foreman under a slab.
            WestKit.TallProp(m, 125.25f, 8);
            WestKit.TallProp(m, 130.75f, 8);
            m.Box(Mat.Stone, 128, 13.5f, 6, 1.2f).Heavy();
            m.Target("west_heavy", 128, 8);
            m.Hang("oil_lamp", 116, 15.45f, 1.5f);

            // Second set: the gunslinger, with Dan pacing up to the near prop.
            WestKit.TallProp(m, 155.25f, 8);
            WestKit.TallProp(m, 160.75f, 8);
            m.Box(Mat.Stone, 158, 13.5f, 6, 1.2f).Heavy();
            m.Target("west_gunslinger", 158, 8).Bark("Sign the paper, old-timer. The roof ain't gettin' any younger.");
            m.Guard("west_bomber", 150, 8).Patrol(146, 154);

            // The hostages, and the dynamite nobody should touch.
            m.Prop("dynamite", 168.4f, 8);
            m.Hostage("west_miner", 172, 8).Sit();
            m.Hostage("west_miner", 174.2f, 8).Sit();
            m.Hostage("west_miner", 176.4f, 8).Sit().Bark("Mind the dynamite, son! Mind it!");
            m.Prop("crate", 180, 8);
            m.Prop("barrel", 181.2f, 8);

            // Outside.
            m.Prop("mine_cart", 36, 20);
            m.Prop("crate", 42, 20);
            m.Prop("crate", 43.1f, 20);

            m.Coins(54, 21.5f, 94, 12, 6);
            m.Focus(98, 11.5f).Focus(140, 12.5f);
            m.Relic(145, 22.5f);                                  // up the raise in the gallery roof

            m.Decor("rail_signal", 46, 20).Decor("rope_coil", 40, 20).Decor("bush", 14, 20).Decor("barrel_cactus", 24, 20)
             .Decor("rock_small", 30, 20).Decor("bones", 112, 8).Decor("rock_small", 134, 8).Decor("rope_coil", 164, 8)
             .Decor("wanted_poster", 49.4f, 22, 1f, 1).Decor("rock_small", 186, 8);
            m.Wildlife("vulture", 30, 30, 2).Wildlife("rattlesnake", 110, 8, 1).Wildlife("armadillo", 20, 20, 1);

            m.Optional(OptKind.ChainReaction, 3).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 11 — the stockyard. Three corral gates, two powder wagons going back and forth.</summary>
        public static MissionDef BeefWithTheManagement()
        {
            var m = new MissionBuilder("Beef With the Management", MissionType.Siege)
                .Summary("Calloway's stockyard holds two thousand head behind three gates. Open the gates. All the way.")
                .Size(190, 52).Archer(8, 12).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "Calloway has cornered the beef. Two thousand head at the railhead, behind three gates, waiting for a price I cannot match.")
                .Brief("hero", "You want the cattle shot.")
                .Brief("client", "I want the cattle everywhere. A steer in every street from here to Tucson. Break the gates and the herd will see to the market.")
                .Brief("hero", "The wagons going up and down have barrels on them.")
                .Brief("client", "Blasting powder, for stumps. They stop at the gates to turn round. I thought you'd like that.")
                .Outro("hero", "Three gates open. The price of beef has fallen and is currently running down Main Street.")
                .Hint("Each gate has something heavy or explosive near it. The powder wagons pause at the gates: that is the moment.");

            m.Ground(-10, 12, 16, 12, 26, 6, 200, 6);

            // Gate one, and the powder wagon that turns round in front of it.
            m.Box(Mat.Wood, 66, 6, 0.8f, 3.6f).Static().Hp(30).Flammable().Objective();
            var w1 = m.Prop("wagon", 46, 6).Path(3, LoopMode.PingPong, 63.6f, 6.8f).Dwell(1.5f);
            m.Prop("tnt_barrel", 47.1f, 7.6f).Hp(5).On(w1);
            m.Guard("west_outlaw", 45.2f, 7.6f).On(w1).Sit().Bark("Whoa, mule. Feller's got a bow.");

            // Gate two, under the feed hopper on the loading gantry.
            m.Box(Mat.Wood, 104, 6, 0.8f, 3.6f).Static().Hp(30).Flammable().Objective();
            m.Block(Mat.Wood, 98, 22, 110, 23);
            m.Backdrop(Mat.Wood, 98, 6, 98, 22, 99, 22, 99, 6);
            m.Backdrop(Mat.Wood, 109, 6, 109, 22, 110, 22, 110, 6);
            m.HangBox(Mat.Stone, 104, 22, 6, 2, 1.6f).Heavy();
            m.Prop("crate", 105.7f, 6);
            m.Prop("dynamite", 105.7f, 7);
            m.Guard("west_heavy", 101.4f, 6);

            // Gate three, in the shadow of the yard tank, with the second wagon.
            m.Box(Mat.Wood, 142, 6, 0.8f, 3.6f).Static().Hp(30).Flammable().Objective();
            m.Block(Mat.Stone, 143.5f, 6, 152, 11);
            WestKit.Tower(m, 145.7f, 11);
            m.Guard("west_gunslinger", 149.6f, 11);
            var w2 = m.Prop("wagon", 120, 6).Path(3, LoopMode.PingPong, 139.6f, 6.8f).Dwell(1.5f);
            m.Prop("dynamite", 121.1f, 7.6f).On(w2);
            m.Prop("crate", 119.4f, 7.6f).On(w2);

            m.Civilian("west_miner", 84, 6).Busy().Bark("Beans is beans. Don't shoot the cook.");
            m.Prop("wagon", 87.5f, 6);
            m.Prop("barrel", 81.6f, 6);
            m.Prop("cactus", 32, 6);

            m.Coins(30, 16, 44, 13, 4);
            m.Boost(60, 19).Focus(92, 17).Focus(126, 15);
            m.Relic(156, 7.4f);                                   // tucked behind the tank plinth

            m.Decor("windmill", 114, 6, 1.4f, -2).Decor("trough", 72, 6).Decor("trough", 110, 6).Decor("hitching_post", 69, 6)
             .Decor("hitching_post", 75, 6).Decor("hitching_post", 107.5f, 6).Decor("hitching_post", 146, 6, 1f, 1).Decor("cow_skull", 58, 6)
             .Decor("cow_skull", 132, 6).Decor("tumbleweed", 166, 6).Decor("barrel_cactus", 174, 6).Decor("rail_signal", 182, 6);
            m.Wildlife("vulture", 104, 28, 3).Wildlife("armadillo", 36, 6, 1).Wildlife("rattlesnake", 170, 6, 1);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.ChainReaction, 3);
            return m.Build();
        }

        /// <summary>Mission 12 — the ferry. Land agents crossing a river that keeps what it is given.</summary>
        public static MissionDef CrossPurposes()
        {
            var m = new MissionBuilder("Cross Purposes", MissionType.Assassination)
                .Summary("Calloway's land agents are crossing the Gila by rope ferry. The river is deep. Arrange a swim.")
                .Size(220, 54).Archer(8, 16).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Two of Calloway's land agents are taking the ferry to serve notice on every homestead on the far bank. The notices are in the big one's coat.")
                .Brief("hero", "The big one is in plate again. He will sink beautifully.")
                .Brief("client", "The ferryman is Mr Delgado and he owes me nothing, so leave him dry. There is powder on the deck and an ore bucket over the far landing.")
                .Brief("hero", "A boat that goes back and forth on a rope. We had those. Ours were not explosive.")
                .Outro("hero", "The notices went down with the coat. Mr Delgado says I owe him for a deck. I have referred him to Mrs Thorne.")
                .Hint("Anyone knocked into deep water is gone. The ferry waits three seconds at each bank; the bucket hangs over the far one.");

            m.Ground(-10, 16, 26, 16, 34, 7, 58, 7, 58, 1, 152, 1, 152, 7, 188, 7, 188, 42, 230, 42);
            m.Block(Mat.Stone, 176, 12.6f, 188.5f, 42);           // bluff overhanging a hollow on the far bank
            m.Water(58, 1, 152, 5.6f, 3);
            m.Wind(58, 6.4f, 152, 34, -4, 0);

            // The ferry: twelve metres of deck, four metres a second, three seconds at each landing.
            var ferry = m.Box(Mat.Wood, 64.5f, 5.3f, 12, 1).Unbreakable().Path(4, LoopMode.PingPong, 145.5f, 5.8f).Dwell(3);
            m.Civilian("west_miner", 59.3f, 6.3f).On(ferry).Bark("River don't care who you work for.");
            m.Prop("crate", 61, 6.3f).On(ferry);
            m.Guard("west_outlaw", 62.6f, 6.3f).On(ferry);
            m.Prop("tnt_barrel", 65.5f, 6.3f).Hp(5).On(ferry);
            m.Target("west_gunslinger", 67.1f, 6.3f).On(ferry).Bark("Is that a bow? On a boat? In this century?");
            m.Target("west_heavy", 69.2f, 6.3f).On(ferry);

            // Far landing: the ore boom and its bucket, hanging where the big man will be standing.
            m.Block(Mat.Wood, 154, 7, 156, 25);
            m.Block(Mat.Wood, 144, 24, 156, 25);
            m.Hang("mine_cart", 148.9f, 24, 9);
            m.Guard("west_outlaw", 162, 7).Patrol(158, 168);
            m.Prop("tnt_barrel", 170, 7);
            m.Prop("crate_large", 171.6f, 7);

            // Near landing.
            m.Prop("wagon", 44, 7);
            m.Prop("crate", 50, 7);
            m.Prop("barrel", 51.2f, 7);

            m.Coins(30, 21, 54, 13, 5);
            m.Boost(96, 15).Focus(128, 16).Focus(160, 14);
            m.Relic(184, 9.2f);                                   // the hollow under the far bluff

            m.Decor("hitching_post", 40, 7).Decor("rope_coil", 55, 7).Decor("rail_signal", 56.5f, 7).Decor("bush", 12, 16)
             .Decor("barrel_cactus", 20, 16).Decor("rock_small", 37, 7).Decor("rope_coil", 153, 7).Decor("bush", 174, 7)
             .Decor("cow_skull", 180, 7).Decor("rock_small", 200, 42).Decor("bush", 210, 42);
            m.Wildlife("vulture", 104, 30, 3).Wildlife("armadillo", 46, 7, 1).Wildlife("rattlesnake", 166, 7, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }
    }
}
