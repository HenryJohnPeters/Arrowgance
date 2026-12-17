using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// The six launch eras: identity, palette, cast list and rewards. Missions are attached in
    /// ContentRegistry. To add an era: add a method here, a missions file under Eras/, catalogue
    /// entries for its props and cast, art under Resources/Art, and one Register call.
    /// </summary>
    public static class EraDefs
    {
        private static LineDef L(string who, string text) => new LineDef { who = who, text = text };

        public static EraDef Medieval()
        {
            var e = new EraDef
            {
                id = "medieval", order = 10, name = "Medieval Mayhem", period = "England, 1257 or thereabouts",
                tagline = "Castles, grudges and poor fire safety.",
                client = "Lord Varley", clientTitle = "Minor nobility",
                skyTop = "2E5C9E", skyMid = "86B8E0", skyLow = "F3E2B8", haze = "D7E4EC",
                accent = "D9A441", ground = "5C4A32", groundTop = "5F8F3C", rock = "7C766C",
                terrain = Mat.Dirt, wildlife = new[] { "crow", "rabbit", "chicken" }, rewardBow = "warbow",
            };
            e.rewards[6] = "arrow:fire";
            e.arrival.Add(L("narrator", "England, 1257. A mercenary takes a bow from a barrow. It has been humming ever since."));
            e.arrival.Add(L("client", "You're the archer with the unusual bow. I have a list of men who have wronged me. Start at the top."));
            e.departure.Add(L("hero", "Blackthorne's dead and the bow is glowing. I didn't ask it to."));
            e.departure.Add(L("narrator", "The air split open, and England went with it."));
            return e;
        }

        public static EraDef Prehistoric()
        {
            var e = new EraDef
            {
                id = "prehistoric", order = 20, name = "Prehistoric Problems", period = "Quite some time ago",
                tagline = "Before history. Before manners.",
                client = "Oona", clientTitle = "Tribal elder",
                skyTop = "7A2E4A", skyMid = "E0784A", skyLow = "FFD890", haze = "F0C8A0",
                accent = "E86A30", ground = "4A3428", groundTop = "6E7A2C", rock = "5E4E48",
                terrain = Mat.Stone, wildlife = new[] { "pterosaur", "dragonfly", "lizard" }, rewardBow = "bonebow",
            };
            e.rewards[5] = "arrow:split";
            e.arrival.Add(L("hero", "No castle, no road, no England. Just a volcano."));
            e.arrival.Add(L("client", "You fell out of the sky holding a bow. My people think you are a god. I think you can help me with Grok."));
            e.departure.Add(L("client", "Grok is gone. My people will tell this story for a long time, and get most of it wrong."));
            e.departure.Add(L("hero", "The bow's humming again."));
            return e;
        }

        public static EraDef Roman()
        {
            var e = new EraDef
            {
                id = "roman", order = 30, name = "Roman Ruin", period = "Rome, AD 80",
                tagline = "Civilisation, with a body count.",
                client = "Senator Flavius Cautus", clientTitle = "Senator of Rome",
                skyTop = "2A6CB8", skyMid = "9CD0F0", skyLow = "FFF0C8", haze = "F4E8D0",
                accent = "C8352C", ground = "8A6A48", groundTop = "B89A68", rock = "C8BCA8",
                terrain = Mat.Stone, wildlife = new[] { "dove", "goat", "seagull" }, rewardBow = "legion",
            };
            e.rewards[5] = "arrow:pierce";
            e.arrival.Add(L("hero", "Roads, marble, running water. I could get used to this."));
            e.arrival.Add(L("client", "An archer from nowhere, with a bow nobody can explain. Rome has problems, and I would rather not be seen solving them."));
            e.departure.Add(L("client", "The Champion is dead and the crowd loves you. Leave before they change their minds."));
            e.departure.Add(L("hero", "The bow agrees."));
            return e;
        }

        public static EraDef West()
        {
            var e = new EraDef
            {
                id = "west", order = 40, name = "Wild West", period = "Arizona Territory, 1881",
                tagline = "Everyone has a gun. You have brought a stick.",
                client = "Mrs Abigail Thorne", clientTitle = "Thorne's Dry Goods",
                skyTop = "3A6AA8", skyMid = "F0A860", skyLow = "FFE0A0", haze = "F8D8B0",
                accent = "C8622C", ground = "9A5A34", groundTop = "C88A4C", rock = "B06A40",
                terrain = Mat.Dirt, wildlife = new[] { "vulture", "armadillo", "rattlesnake" }, rewardBow = "repeater",
            };
            e.rewards[5] = "arrow:explosive";
            e.arrival.Add(L("hero", "Hot, flat, and every man here carries a gun."));
            e.arrival.Add(L("client", "You'll be wanting work. Mr Calloway owns the railroad, the bank and the sheriff. I'd like him to own less."));
            e.departure.Add(L("client", "Calloway's railroad belongs to me now. Pleasure doing business, Mr...?"));
            e.departure.Add(L("hero", "I don't give it."));
            return e;
        }

        public static EraDef Sixties()
        {
            var e = new EraDef
            {
                id = "sixties", order = 50, name = "Criminal Sixties", period = "London, 1966",
                tagline = "Sharp suits. Blunt instruments.",
                client = "Detective Inspector Hale", clientTitle = "Scotland Yard, off the record",
                skyTop = "1C1840", skyMid = "5A3A78", skyLow = "E87A90", haze = "8A6AA0",
                accent = "F03E8C", ground = "3A3A44", groundTop = "55555F", rock = "6A5A58",
                terrain = Mat.Stone, wildlife = new[] { "pigeon", "alley_cat", "rat" }, rewardBow = "carnaby",
            };
            e.rewards[5] = "arrow:frost";
            e.arrival.Add(L("hero", "England again. Seven hundred years late."));
            e.arrival.Add(L("client", "The Marsh firm runs half of London and I can't touch them. You, on the other hand, don't officially exist."));
            e.departure.Add(L("client", "Ronnie Marsh, killed by a man in a tabard. I'm writing it up as a gas leak."));
            e.departure.Add(L("hero", "The bow's restless again."));
            return e;
        }

        public static EraDef Future()
        {
            var e = new EraDef
            {
                id = "future", order = 60, name = "Future Imperfect", period = "New Croydon, 2491",
                tagline = "Everything works. Nothing works properly.",
                client = "MABEL", clientTitle = "City maintenance AI",
                skyTop = "081428", skyMid = "183C6C", skyLow = "40C8D8", haze = "2C6A90",
                accent = "38E8D0", ground = "1E2A3A", groundTop = "3A566E", rock = "2A3A4E",
                terrain = Mat.Metal, wildlife = new[] { "mini_drone", "cleaner_bot", "robo_pigeon" }, rewardBow = "magrail",
            };
            e.rewards[5] = "arrow:shock";
            e.arrival.Add(L("hero", "Glass towers and flying carriages, and nobody looks happy about any of it."));
            e.arrival.Add(L("client", "I am MABEL, the city's maintenance system. Management has made this city dangerous. I want management removed."));
            e.departure.Add(L("client", "OSWALD is offline. Efficiency is down forty percent, and everyone seems happier."));
            e.departure.Add(L("hero", "The bow's gone quiet for the first time since the barrow. I don't trust it."));
            e.departure.Add(L("narrator", "He was right not to."));
            return e;
        }

        // ------------------------------------------------------------------ The Extended Warranty (premium)
        // Five further eras sold as one purchase; see docs/PREMIUM_ERAS.md. They form their own track.

        public static EraDef Egypt()
        {
            var e = new EraDef
            {
                id = "egypt", order = 70, name = "Pyramid Schemes", period = "The Nile, 1250 BC, give or take a dynasty",
                tagline = "Built to last. Mostly to last you.",
                client = "Khentet", clientTitle = "Overseer of Royal Works",
                skyTop = "1F4E9A", skyMid = "7FC4E8", skyLow = "FFE6A8", haze = "F2DFB4",
                accent = "3B5BD6", ground = "A07A48", groundTop = "D8B878", rock = "C9A26A",
                terrain = Mat.Dirt, wildlife = new[] { "ibis", "scarab", "desert_cat" }, rewardBow = "overseer",
                pack = Balance.PackWarranty,
            };
            e.rewards[5] = "trail:sandstorm";
            e.arrival.Add(L("narrator", "The bow had been quiet for a week. Then it wasn't."));
            e.arrival.Add(L("hero", "Sand, half a pyramid, and everyone carrying something heavy uphill."));
            e.arrival.Add(L("client", "You came through my scaffolding. I am Khentet, overseer of the Pharaoh's works, and the Treasury is robbing me."));
            e.departure.Add(L("client", "The Vizier is entombed, ahead of schedule. Nothing else in this kingdom ever has been."));
            e.departure.Add(L("hero", "The bow's humming. North, I think. Somewhere colder."));
            return e;
        }
    }
}
