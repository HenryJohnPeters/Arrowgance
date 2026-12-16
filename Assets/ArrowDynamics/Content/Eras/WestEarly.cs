using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Wild West missions 1–5: one idea each. Dynamite, fire and whiskey, the water tower,
    /// a rockfall and Dynamite Dan. Completing mission 5 unlocks explosive arrows.
    /// </summary>
    internal static class WestEarly
    {
        /// <summary>Mission 1 — dynamite. Two toughs under an awning beside a crate of it; their foreman under the shop sign.</summary>
        public static MissionDef AStickToAGunfight()
        {
            var m = new MissionBuilder("A Stick to a Gunfight", MissionType.Assassination)
                .Summary("Three Pruitt Brothers hands are scaring custom off Main Street. Clear the porch.")
                .Size(120, 44).Archer(8, 6).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Pruitt Brothers Feed & Grain keep three men on their porch to discourage my customers. I want them off the shelf.")
                .Brief("hero", "They all have pistols.")
                .Brief("client", "And you have brought a stick. They have also left a crate of dynamite by the door. Call it a discount.")
                .Brief("hero", "Where I come from we burn things down by hand. This feels like cheating. I'll allow it.")
                .Outro("hero", "Porch is clear. One of them asked what the bow was for. It was explained to him.")
                .Hint("Dynamite goes off when struck. The awning stops a lobbed arrow: come in flat over the wagon, or steer under it.");

            m.Ground(-10, 6, 30, 6, 36, 7, 130, 7);

            // Pruitt Brothers Feed & Grain: three storeys of false front, floors at 7, 11.5 and 16.
            m.Building(Mat.Wood, 60, 80, 7, 3, 4.5f);
            m.Backdrop(Mat.Wood, 60.6f, 7, 60.6f, 20, 79.4f, 20, 79.4f, 7);
            m.Platform(Mat.Wood, 48, 60, 11.5f);          // boardwalk awning, doubling as the balcony
            m.Block(Mat.Wood, 48, 9.2f, 48.5f, 11);       // its fascia board: keeps lobbed arrows out
            m.Block(Mat.Wood, 53, 20, 60, 20.5f);         // sign beam jutting from the roof line

            // Under the awning: two hands and the crate they should not be leaning on.
            m.Prop("wagon", 43, 7);
            m.Target("west_outlaw", 51.5f, 7).Bark("Who brings a bow to a gunfight?");
            m.Prop("crate", 53.5f, 7);
            m.Prop("dynamite", 53.5f, 8);
            m.Target("west_outlaw", 55.5f, 7).Busy();
            m.Prop("barrel", 58.4f, 7);

            // On the balcony: the foreman, behind crates, under the sign.
            m.Stack("crate", 50.5f, 11.5f, 2);
            m.Target("west_gunslinger", 56, 11.5f).Bark("Mister, the circus is two towns over.");
            m.Hang("saloon_sign", 56, 20, 2.5f);

            m.Civilian("west_miner", 92, 7).Patrol(88, 98);

            m.Coins(34, 10.4f, 46, 9.6f, 4);
            m.Focus(30, 17);
            m.Relic(70, 17.4f);                           // top-floor storeroom, through the upper doorway

            m.Decor("hitching_post", 39, 7).Decor("trough", 46.5f, 7, 1f, 1).Decor("saloon_doors", 60.3f, 7, 1f, 1).Decor("wanted_poster", 62, 8.4f)
             .Decor("tumbleweed", 22, 6).Decor("barrel_cactus", 14, 6).Decor("cow_skull", 27, 6).Decor("windmill", 104, 7, 1.2f, -2)
             .Decor("hitching_post", 86, 7).Decor("rock_small", 112, 7);
            m.Wildlife("vulture", 70, 23, 2).Wildlife("armadillo", 20, 6, 1).Wildlife("rattlesnake", 100, 7, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }

        /// <summary>Mission 2 — fire. A bonded whiskey store, three lots of stock and two oil lamps.</summary>
        public static MissionDef ProofPositive()
        {
            var m = new MissionBuilder("Proof Positive", MissionType.Sabotage)
                .Summary("The Pruitts keep their whiskey in a barn with two oil lamps. Write off all three lots.")
                .Size(120, 44).Archer(8, 6).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "The Pruitts undercut me on whiskey. Three lots, bonded, in that barn. I'd like their stock to depreciate.")
                .Brief("hero", "You want it stolen?")
                .Brief("client", "I want it on fire. There's a lamp by the door and another in the loft. An arrow that goes through a flame keeps it.")
                .Brief("hero", "A barn full of spirits, lit by naked flame. I begin to see how this country got so empty.")
                .Outro("hero", "All three lots written off. The smell is extraordinary. Several vultures have sat down.")
                .Hint("Fly an arrow through a lamp flame and it burns. Whiskey barrels set each other off: start the row at one end.");

            m.Ground(-10, 6, 34, 6, 40, 7, 130, 7);

            // The barn stands on a stone loading dock: floor at 9, loft at 15, roof at 21. Doorway on each floor.
            m.Block(Mat.Stone, 54, 7, 98, 9);
            m.Building(Mat.Wood, 56, 96, 9, 2, 6f);
            m.Backdrop(Mat.Wood, 56.6f, 9, 56.6f, 20.5f, 95.4f, 20.5f, 95.4f, 9);
            m.Block(Mat.Stone, 76.5f, 11.6f, 77.5f, 14.5f);       // partition with a doorway under it
            m.Block(Mat.Stone, 88, 21, 89.5f, 24);                // chimney

            // Ground floor: lamp on a crate just inside the door, lot A, then a row of barrels to lot C at the back.
            m.Prop("crate", 58.5f, 9);
            m.Prop("oil_lamp", 58.5f, 10);
            m.Prop("whiskey_barrel", 64, 9);
            m.Prop("whiskey_barrel", 65, 9).Hp(5).Objective();
            m.Prop("whiskey_barrel", 66, 9);
            for (int i = 0; i < 9; i++) m.Prop("whiskey_barrel", 68.2f + i * 2.2f, 9);
            m.Prop("whiskey_barrel", 88, 9).Hp(5).Objective();
            m.Prop("whiskey_barrel", 89, 9);
            m.Prop("crate_large", 92, 9);

            // Loft: lot B on a crate, with a lamp swinging over it.
            m.Prop("crate", 76, 15);
            m.Prop("whiskey_barrel", 76, 16).Hp(5).Objective();
            m.Prop("whiskey_barrel", 74.9f, 15);
            m.Prop("whiskey_barrel", 77.1f, 15);
            m.Hang("oil_lamp", 76, 20.5f, 1.8f);
            m.Prop("sack", 62, 15);
            m.Prop("sack", 63.1f, 15);

            m.Guard("west_outlaw", 48, 7).Patrol(43, 52).Bark("That an arrow? Ain't seen one of them since Pa's time.");
            m.Guard("west_outlaw", 86, 15).Sit();

            m.Coins(38, 13.5f, 52, 11.5f, 4);
            m.Focus(44, 20);
            m.Relic(92, 22.2f);                                   // on the roof, tucked behind the chimney

            m.Decor("hitching_post", 50, 7).Decor("trough", 44, 7).Decor("wanted_poster", 57.4f, 12.4f).Decor("tumbleweed", 26, 6)
             .Decor("barrel_cactus", 18, 6).Decor("cow_skull", 36, 6.6f).Decor("windmill", 108, 7, 1.3f, -2).Decor("bush", 102, 7)
             .Decor("rope_coil", 60, 15).Decor("rock_small", 114, 7);
            m.Wildlife("vulture", 78, 24, 3).Wildlife("armadillo", 28, 6, 1).Wildlife("rattlesnake", 106, 7, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.ChainReaction, 4);
            return m.Build();
        }

        /// <summary>Mission 3 — the water tower. Enforcers in its shade, a bank in the way, one leg to shoot.</summary>
        public static MissionDef TallDrinkOfWater()
        {
            var m = new MissionBuilder("Tall Drink of Water", MissionType.Assassination)
                .Summary("Two water-rights enforcers are charging by the cup beneath the town tank. Refresh them.")
                .Size(125, 48).Archer(8, 11).Quiver(4).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "Two gentlemen have fenced off the town water and are selling it back by the cup. I sell cups. I resent the competition.")
                .Brief("hero", "The large one is wearing a boiler.")
                .Brief("client", "Stove plate. Arrows won't trouble him. Four tons of water might. The tank stands on two legs and one of them faces you.")
                .Brief("hero", "The bank is in the way.")
                .Brief("client", "The bank is always in the way. Go over it.")
                .Outro("hero", "Water is free again. Briefly it was also everywhere.")
                .Hint("Clear the bank roof, then dive: one arrow through the near leg tips the tank off its plinth.");

            m.FlatGround(6);
            m.Block(Mat.Wood, -4, 6, 15, 11);                     // livery stable: the archer is on its roof

            // The bank: three storeys, a doorway on each, nothing through the back.
            m.Building(Mat.Wood, 36, 50, 6, 3, 6f);
            m.Backdrop(Mat.Wood, 36.6f, 6, 36.6f, 23.5f, 49.4f, 23.5f, 49.4f, 6);

            // Town tank on a stone plinth; the enforcers keep to its shade on the low side.
            m.Block(Mat.Stone, 72, 6, 86, 13);
            WestKit.Tower(m, 74.2f, 13);
            m.Target("west_heavy", 70.7f, 6).Bark("Nickel a cup. Dime if you stare.");
            m.Target("west_gunslinger", 69.2f, 6);
            m.Guard("west_outlaw", 81, 13).Patrol(79, 85);
            m.Prop("tnt_barrel", 77.3f, 13);                      // blasting powder left by the far leg
            m.Block(Mat.Wood, 50, 20, 55, 20.5f);                 // the bank's sign bracket
            m.Hang("saloon_sign", 53, 20, 3);
            m.Prop("barrel", 66.5f, 6);
            m.Prop("crate", 64.8f, 6);

            m.Civilian("west_miner", 57, 6).Bark("He's got a bow. A bow, Martha.");
            m.Civilian("west_miner", 59, 6).Busy();

            m.Coins(30, 27, 52, 27, 5);
            m.Focus(54, 25);
            m.Relic(45, 19.4f);                                   // the bank's top floor, through its front doorway

            m.Decor("trough", 58, 6).Decor("hitching_post", 31, 6).Decor("wanted_poster", 37.2f, 9.2f).Decor("saloon_doors", 36.3f, 6, 1f, 1)
             .Decor("tumbleweed", 24, 6).Decor("windmill", 100, 6, 1.3f, -2).Decor("barrel_cactus", 93, 6).Decor("cow_skull", 110, 6)
             .Decor("rope_coil", 83, 13).Decor("bush", 118, 6);
            m.Wildlife("vulture", 74, 21, 2).Wildlife("armadillo", 96, 6, 2).Wildlife("rattlesnake", 114, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 4 — rockfall. A grizzly denning under a loose overhang.</summary>
        public static MissionDef GrinAndBearIt()
        {
            var m = new MissionBuilder("Grin and Bear It", MissionType.Hunt)
                .Summary("A grizzly has moved into the pass the mule trains use. The mesa above it is loose.")
                .Size(120, 52).Archer(8, 10).Quiver(5).Time(TimeOfDay.Dawn)
                .Brief("client", "Something in Dead Mule Pass has eaten two of my mules and frightened a third into Mexico. Deliveries are late.")
                .Brief("hero", "A bear. We have those. Had those. Ours were smaller and belonged to the King.")
                .Brief("client", "This one belongs to nobody and is the size of a privy. The rock over its den is rotten. I'd start there.")
                .Outro("hero", "The pass is open. The prospector on the rock says he was never worried. He has not come down yet.")
                .Hint("Arrows only annoy a grizzly unless they find its head. Loose rocks fall when struck: time one over its path.");

            m.Ground(-10, 10, 14, 10, 24, 6, 84, 6, 84, 36, 130, 36);
            m.Block(Mat.Stone, 60, 21, 84.5f, 27);                // the overhang: the den is the hollow beneath it
            m.Block(Mat.Stone, 38, 6, 42, 17.5f);                 // rock spire with a treed prospector

            m.Target("west_bear", 60, 6).Patrol(44, 80);
            m.Civilian("west_miner", 40.6f, 17.5f).Bark("Shoot it! No, wait till it ain't lookin' at me!");

            // Loose rock: one wedged on the spire, one on the lip of the overhang, two slabs in the den roof.
            WestKit.LooseRock(m, 43.1f, 14);
            WestKit.LooseRock(m, 58.9f, 21.3f);
            m.Box(Mat.Stone, 67, 19.4f, 3, 1.6f).Precarious().Heavy();
            m.Box(Mat.Stone, 77, 19.4f, 3, 1.6f).Precarious().Heavy();

            m.Prop("cactus", 30, 6);
            m.Prop("cactus", 34.5f, 6);
            m.Prop("crate", 82, 6);
            m.Prop("barrel", 83, 6);

            m.Coins(46, 21, 58, 19.5f, 4);
            m.Focus(36, 22);
            m.Relic(82, 17.5f);                                   // the back of the den, up under the roof

            m.Decor("bones", 72, 6).Decor("bones", 79, 6).Decor("cow_skull", 66, 6).Decor("barrel_cactus", 18, 8.4f).Decor("rock_small", 50, 6)
             .Decor("bush", 12, 10).Decor("tumbleweed", 56, 6).Decor("rock_small", 96, 36).Decor("bush", 104, 36);
            m.Wildlife("vulture", 70, 30, 3).Wildlife("rattlesnake", 26, 6, 1).Wildlife("armadillo", 52, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 5 — Dynamite Dan. A prospector in an ore cage, and a man you must not drop it on.</summary>
        public static MissionDef TheFuseIsMightier()
        {
            var m = new MissionBuilder("The Fuse Is Mightier", MissionType.Rescue)
                .Summary("A prospector hangs in an ore cage over the Pruitt mine head. The man pacing beneath it is mostly dynamite.")
                .Size(112, 50).Archer(8, 13).Quiver(4).Time(TimeOfDay.Night)
                .Brief("client", "Old Zeke found silver and would not sell to the Pruitts, so they have hung him up like a ham. He owes me for a shovel.")
                .Brief("hero", "Cut the rope, catch the man. Simple.")
                .Brief("client", "The fellow walking under the cage is Dynamite Dan. He wears his stock. Drop anything on him and you will be collecting Zeke with a rake.")
                .Brief("hero", "A man dressed as an explosion. And they looked at me oddly.")
                .Outro("hero", "Zeke is down and largely intact. Dan is over a wide area. The Pruitts, it turns out, bank with a Mr Calloway.")
                .Hint("Dan explodes when he dies, taking his neighbours with him. Deal with him first, then cut the cage rope or hit the brake on top of the frame.");

            m.Ground(-10, 13, 16, 13, 28, 7, 80, 7, 80, 1.5f, 84, 1.5f, 84, 7, 122, 7);

            // Head frame: boarded on the side facing the archer from 14 m up, open below; full post behind.
            m.Block(Mat.Wood, 63.5f, 14, 64.5f, 26);
            m.Block(Mat.Wood, 76.5f, 7, 77.5f, 26);
            m.Block(Mat.Wood, 63, 25, 78, 26);
            var cage = m.Hang("cage", 70.5f, 25, 6.5f);
            m.Captive("west_miner", cage).Bark("Mind the feller underneath! He's delicate!");

            m.Guard("west_bomber", 70, 7).Patrol(66, 75).Bark("Nobody light nothin'.");
            m.Guard("west_outlaw", 64.9f, 7).Sit();
            m.Guard("west_outlaw", 67.1f, 7).Bark("Is that... is he fixin' to throw that?");
            m.Prop("crate", 62.6f, 7);
            m.Prop("barrel", 61.4f, 7);

            // The winch brake, up on top of the frame: a second way to let the cage go.
            m.Lever(74, 26).Does(cage.rope, Verb.Break);
            m.Prop("crate_large", 90, 7);
            m.Prop("mine_cart", 96, 7);

            m.Coins(30, 12, 44, 10, 4);
            m.Focus(52, 11);
            m.Relic(82, 3);                                       // down the open shaft behind the frame

            m.Decor("rail_signal", 99, 7).Decor("rope_coil", 88.6f, 7).Decor("wanted_poster", 77.6f, 9, 1f, 1).Decor("rock_small", 36, 7)
             .Decor("bush", 46, 7).Decor("barrel_cactus", 22, 10).Decor("cow_skull", 103, 7).Decor("tumbleweed", 107, 7);
            m.Wildlife("vulture", 70, 27, 2).Wildlife("rattlesnake", 40, 7, 1).Wildlife("armadillo", 105, 7, 1);

            m.Optional(OptKind.MultiKill, 3).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }
    }
}
