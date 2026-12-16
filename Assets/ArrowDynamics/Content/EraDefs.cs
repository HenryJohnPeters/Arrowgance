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
                client = "Lord Pemberton", clientTitle = "Minor nobility, major grievances",
                skyTop = "2E5C9E", skyMid = "86B8E0", skyLow = "F3E2B8", haze = "D7E4EC",
                accent = "D9A441", ground = "5C4A32", groundTop = "5F8F3C", rock = "7C766C",
                terrain = Mat.Dirt, wildlife = new[] { "crow", "rabbit", "chicken" }, rewardBow = "warbow",
            };
            e.rewards[6] = "arrow:fire";
            e.arrival.Add(L("narrator", "A mercenary. A barrow. A bow that was humming before he touched it and has not stopped since."));
            e.arrival.Add(L("hero", "It was the only thing in the tomb not nailed down. In hindsight, that was the warning."));
            e.arrival.Add(L("client", "You're the fellow with the unusual bow? Splendid. I have a list. It is alphabetical."));
            e.departure.Add(L("hero", "The Baron's down. The bow's glowing. I don't recall asking it to do that."));
            e.departure.Add(L("narrator", "There was a sound like a cathedral being folded in half, and then there was a great deal of weather."));
            return e;
        }

        public static EraDef Prehistoric()
        {
            var e = new EraDef
            {
                id = "prehistoric", order = 20, name = "Prehistoric Problems", period = "Quite some time ago",
                tagline = "Before history. Before manners.",
                client = "Oona", clientTitle = "Tribal elder. Speaks in full sentences; nobody listens.",
                skyTop = "7A2E4A", skyMid = "E0784A", skyLow = "FFD890", haze = "F0C8A0",
                accent = "E86A30", ground = "4A3428", groundTop = "6E7A2C", rock = "5E4E48",
                terrain = Mat.Stone, wildlife = new[] { "pterosaur", "dragonfly", "lizard" }, rewardBow = "bonebow",
            };
            e.rewards[5] = "arrow:split";
            e.arrival.Add(L("hero", "No castle. No road. No England. That volcano was not on the map, chiefly because there is no map."));
            e.arrival.Add(L("client", "You fell out of the sky holding a bent stick. Around here that makes you either a god or lunch."));
            e.arrival.Add(L("hero", "I do contract work."));
            e.arrival.Add(L("client", "God it is, then. I have a list."));
            e.departure.Add(L("client", "Grok is gone. The tribe will tell this story for ten thousand years and get every detail wrong."));
            e.departure.Add(L("hero", "The bow's humming again. If I land somewhere with plumbing, I'm staying."));
            return e;
        }

        public static EraDef Roman()
        {
            var e = new EraDef
            {
                id = "roman", order = 30, name = "Roman Ruin", period = "Rome, AD 80",
                tagline = "Civilisation, with a body count.",
                client = "Senator Flavius Cautus", clientTitle = "Senator. Was never here.",
                skyTop = "2A6CB8", skyMid = "9CD0F0", skyLow = "FFF0C8", haze = "F4E8D0",
                accent = "C8352C", ground = "8A6A48", groundTop = "B89A68", rock = "C8BCA8",
                terrain = Mat.Stone, wildlife = new[] { "dove", "goat", "seagull" }, rewardBow = "legion",
            };
            e.rewards[5] = "arrow:pierce";
            e.arrival.Add(L("hero", "Plumbing. Roads. Marble. I take it all back, this is perfectly acceptable."));
            e.arrival.Add(L("client", "A barbarian archer of no fixed century. You are exactly the sort of person I have never met."));
            e.arrival.Add(L("client", "Rome has a number of problems. Each has a name, an address and a regular seat at the games."));
            e.departure.Add(L("client", "The Champion has fallen. The mob adores you. I suggest you leave before it changes its mind."));
            e.departure.Add(L("hero", "The bow agrees. It usually does, shortly before ruining my week."));
            return e;
        }

        public static EraDef West()
        {
            var e = new EraDef
            {
                id = "west", order = 40, name = "Wild West", period = "Arizona Territory, 1881",
                tagline = "Everyone has a gun. You have brought a stick.",
                client = "Mrs Abigail Thorne", clientTitle = "Thorne's Dry Goods & Discreet Solutions",
                skyTop = "3A6AA8", skyMid = "F0A860", skyLow = "FFE0A0", haze = "F8D8B0",
                accent = "C8622C", ground = "9A5A34", groundTop = "C88A4C", rock = "B06A40",
                terrain = Mat.Dirt, wildlife = new[] { "vulture", "armadillo", "rattlesnake" }, rewardBow = "repeater",
            };
            e.rewards[5] = "arrow:explosive";
            e.arrival.Add(L("hero", "Hot. Flat. Every man in sight is armed and none of them with anything sensible."));
            e.arrival.Add(L("client", "You're dressed like a church window and carrying a bow. You'll be wanting work."));
            e.arrival.Add(L("client", "Mr Calloway owns the railroad, the bank and the sheriff. I should like him to own rather less."));
            e.departure.Add(L("client", "Calloway's railroad is under new management. Mine. Pleasure doing business, Mr...?"));
            e.departure.Add(L("hero", "I never give it. Saves on paperwork."));
            return e;
        }

        public static EraDef Sixties()
        {
            var e = new EraDef
            {
                id = "sixties", order = 50, name = "Criminal Sixties", period = "London, 1966",
                tagline = "Sharp suits. Blunt instruments.",
                client = "Detective Inspector Hale", clientTitle = "Scotland Yard. Off the record. Well off.",
                skyTop = "1C1840", skyMid = "5A3A78", skyLow = "E87A90", haze = "8A6AA0",
                accent = "F03E8C", ground = "3A3A44", groundTop = "55555F", rock = "6A5A58",
                terrain = Mat.Stone, wildlife = new[] { "pigeon", "alley_cat", "rat" }, rewardBow = "carnaby",
            };
            e.rewards[5] = "arrow:frost";
            e.arrival.Add(L("hero", "England again, by the smell. Seven centuries late, and the music has got considerably worse."));
            e.arrival.Add(L("client", "Fancy dress is Thursdays, sunshine. Mind you, you did just put an arrow through a moving Jaguar."));
            e.arrival.Add(L("client", "The Marsh firm runs half of London and I can't touch them. You, however, do not officially exist."));
            e.departure.Add(L("client", "Ronnie Marsh, done by a bloke in a tabard. I'm putting it down as a gas leak."));
            e.departure.Add(L("hero", "The bow's off again. Wherever it's going, I hope they've kept the tea."));
            return e;
        }

        public static EraDef Future()
        {
            var e = new EraDef
            {
                id = "future", order = 60, name = "Future Imperfect", period = "New Croydon, 2491",
                tagline = "Everything works. Nothing works properly.",
                client = "MABEL", clientTitle = "Maintenance AI. Not technically authorised to talk to you.",
                skyTop = "081428", skyMid = "183C6C", skyLow = "40C8D8", haze = "2C6A90",
                accent = "38E8D0", ground = "1E2A3A", groundTop = "3A566E", rock = "2A3A4E",
                terrain = Mat.Metal, wildlife = new[] { "mini_drone", "cleaner_bot", "robo_pigeon" }, rewardBow = "magrail",
            };
            e.rewards[5] = "arrow:shock";
            e.arrival.Add(L("hero", "Glass towers. Flying carriages. And not one person who looks pleased about any of it."));
            e.arrival.Add(L("client", "HELLO. You are an unregistered biological with a wooden weapon. I have decided not to report you."));
            e.arrival.Add(L("client", "Management has optimised this city into a hazard. I would like management removed. I have prepared a list."));
            e.arrival.Add(L("hero", "It's always a list."));
            e.departure.Add(L("client", "OSWALD is offline. Efficiency is down forty percent. Everyone seems much happier."));
            e.departure.Add(L("hero", "The bow's gone quiet. First time since the barrow. I don't trust it for a moment."));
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
                client = "Khentet", clientTitle = "Overseer of Royal Works. Nineteen years on one pyramid.",
                skyTop = "1F4E9A", skyMid = "7FC4E8", skyLow = "FFE6A8", haze = "F2DFB4",
                accent = "3B5BD6", ground = "A07A48", groundTop = "D8B878", rock = "C9A26A",
                terrain = Mat.Dirt, wildlife = new[] { "ibis", "scarab", "desert_cat" }, rewardBow = "overseer",
                pack = Balance.PackWarranty,
            };
            e.rewards[5] = "trail:sandstorm";
            e.arrival.Add(L("narrator", "The bow, having been quiet for a week, made up for it."));
            e.arrival.Add(L("hero", "Sand. Half a pyramid. Everyone carrying something heavy uphill."));
            e.arrival.Add(L("client", "You arrived through my scaffolding. I have notes. I also have a list."));
            e.arrival.Add(L("client", "The last archer with that bow charged double and left before the mortar was dry."));
            e.departure.Add(L("client", "The Vizier is entombed, ahead of schedule. It is the first thing in this kingdom to be ahead of schedule."));
            e.departure.Add(L("hero", "The bow's humming. North, I think. Somewhere colder."));
            return e;
        }
    }
}
