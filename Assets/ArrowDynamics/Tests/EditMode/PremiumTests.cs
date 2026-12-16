using System.Collections.Generic;
using ArrowDynamics.Content;
using ArrowDynamics.Core;
using NUnit.Framework;

namespace ArrowDynamics.Tests
{
    /// <summary>The Royal Warrant: what the full game opens, pays and grants, and what the free game keeps.</summary>
    public class PremiumTests
    {
        [OneTimeSetUp]
        public void Load() => ContentRegistry.EnsureLoaded();

        [TearDown]
        public void ResetEdition() => Profile.PremiumEdition = false;

        private static Profile Cleared(int eras)
        {
            var p = new Profile();
            for (int e = 0; e < eras; e++)
                foreach (var m in EraCatalog.All[e].Missions) p.CompleteMission(m, new MissionStats { score = 500 });
            return p;
        }

        [Test]
        public void WarrantIsTheFirstProductAndANonConsumable()
        {
            var w = Balance.Product(Balance.ProductPremium);
            Assert.IsNotNull(w);
            Assert.AreSame(w, Balance.Products[0], "the shop leads with the full game");
            Assert.IsFalse(w.consumable);
            Assert.IsNotEmpty(w.perks);
            foreach (var id in Balance.PremiumIncludes) Assert.IsNotNull(Balance.Product(id));
        }

        [Test]
        public void PitchMatchesTheContent()
        {
            // The warrant is the launch campaign; premium eras are The Extended Warranty and are not counted.
            int launchMissions = 0;
            foreach (var era in EraCatalog.All) if (!era.Premium) launchMissions += era.Missions.Length;
            Assert.AreEqual(6, EraCatalog.LaunchEraCount, "the offer says 6 eras");
            Assert.AreEqual(120, launchMissions, "the offer says 120 contracts");
            Assert.Less(Balance.FreeEras, EraCatalog.LaunchEraCount, "something must be left to unlock");
            Assert.Less(Balance.TasterContracts, EraCatalog.All[Balance.FreeEras].Missions.Length);
            var sovereign = Balance.Bow("sovereign");
            Assert.IsTrue(sovereign.premium);
            Assert.AreEqual(1, sovereign.quiver);
            Assert.AreEqual(1.12f, sovereign.power, 1e-4);
        }

        [Test]
        public void FreeErasAndTastersArePlayableTheRestNeedsTheWarrant()
        {
            var p = new Profile();
            foreach (var era in EraCatalog.All)
                foreach (var m in era.Missions)
                {
                    bool expected = !era.Premium && EraCatalog.IndexOf(era.id) >= Balance.FreeEras && m.index > Balance.TasterContracts;
                    Assert.AreEqual(expected, p.RequiresPremium(m), m.id);
                }
            Assert.AreEqual((EraCatalog.LaunchEraCount - Balance.FreeEras) * (20 - Balance.TasterContracts), p.ContractsBehindWarrant());
        }

        [Test]
        public void PremiumErasAreTheExtendedWarrantyNotTheRoyalWarrant()
        {
            var p = new Profile();
            int premiumEras = 0;
            foreach (var era in EraCatalog.All)
            {
                if (!era.Premium) continue;
                premiumEras++;
                Assert.IsFalse(Profile.IsWarrantEra(era), era.id + " is sold whole by its pack");
                foreach (var m in era.Missions) Assert.IsFalse(p.RequiresPremium(m), m.id);
            }
            Assert.Greater(premiumEras, 0);

            p.GrantProduct(Balance.ProductPremium);
            Assert.IsFalse(p.OwnsProduct(Balance.ProductWarranty), "the Royal Warrant is the launch campaign only");
            Assert.That(Balance.PremiumIncludes, Has.No.Member(Balance.ProductWarranty));
            foreach (var era in EraCatalog.All) Assert.AreEqual(!era.Premium, p.Owns(era), era.id);

            p.GrantProduct(Balance.ProductWarranty);
            Assert.IsTrue(p.OwnsProduct(Balance.ProductWarranty));
            Assert.IsTrue(p.IsPremium, "buying the pack keeps the warrant");
            foreach (var era in EraCatalog.All) Assert.IsTrue(p.Owns(era), era.id);
        }

        [Test]
        public void FreePlayerReachesTheWarrantWallInTheFirstWarrantEra()
        {
            var p = Cleared(Balance.FreeEras);
            var era = EraCatalog.All[Balance.FreeEras];
            Assert.IsTrue(p.IsEraUnlocked(era), "progression still opens the portal");
            for (int i = 0; i < Balance.TasterContracts; i++)
            {
                Assert.IsTrue(p.CanPlay(era.Missions[i]), "taster " + (i + 1));
                p.CompleteMission(era.Missions[i], new MissionStats { score = 500 });
            }
            var wall = era.Missions[Balance.TasterContracts];
            Assert.AreEqual(wall, p.Frontier(), "Continue points at the wall, where the offer is shown");
            Assert.IsTrue(p.IsMissionUnlocked(wall));
            Assert.IsFalse(p.CanPlay(wall));
        }

        [Test]
        public void WarrantOpensEverythingAndCompletedContractsAreNeverTakenAway()
        {
            var p = new Profile();
            var late = EraCatalog.LastLaunchEra.Missions[10];
            Assert.IsTrue(p.RequiresPremium(late));
            p.GrantProduct(Balance.ProductPremium);
            Assert.IsFalse(p.RequiresPremium(late));
            Assert.AreEqual(0, p.ContractsBehindWarrant());

            // A save that somehow holds a completed warrant contract (say, a refund) keeps it playable.
            var q = new Profile();
            q.CompleteMission(late, new MissionStats { score = 10 });
            Assert.IsFalse(q.RequiresPremium(late));
        }

        [Test]
        public void GrantIsIdempotentAndPaysTheWelcomePurseOnce()
        {
            var p = new Profile();
            p.GrantProduct(Balance.ProductPremium);
            Assert.AreEqual(Balance.PremiumWelcomeCoins, p.data.coins);
            p.GrantProduct(Balance.ProductPremium); // a restore, or Google Play re-delivering at start-up
            Assert.AreEqual(Balance.PremiumWelcomeCoins, p.data.coins);
            Assert.IsTrue(p.IsPremium);
            Assert.IsTrue(p.AdsRemoved);
            Assert.IsTrue(p.IsUnlocked("bow:sovereign"));
            Assert.IsTrue(p.OwnsProduct(Balance.ProductWardrobe), "the wardrobe comes with the warrant");
            Assert.IsTrue(p.OwnsProduct(Balance.ProductRemoveAds));
            Assert.IsTrue(p.Equip("bow:sovereign"));
            Assert.AreEqual(1.12f, p.ArrowStats().maxLaunchSpeed / p.UpgradeValue(UpgradeTrack.Power), 1e-4);
        }

        [Test]
        public void PremiumBowIsNotFreeAndSurvivesASaveRoundTrip()
        {
            var p = new Profile();
            Assert.IsFalse(p.IsUnlocked("bow:sovereign"));
            Assert.IsFalse(p.Equip("bow:sovereign"));
            p.GrantProduct(Balance.ProductPremium);
            p.Equip("bow:sovereign");
            var copy = new Profile(p.data);
            Assert.AreEqual("sovereign", copy.data.bow);
            Assert.IsTrue(copy.IsPremium);
        }

        [Test]
        public void WarrantDoublesContractPayouts()
        {
            var m = EraCatalog.All[0].Missions[0];
            var stats = new MissionStats { score = 3000, arrowsFired = 1 };
            var free = new Profile().CompleteMission(m, stats);
            var paid = new Profile();
            paid.GrantProduct(Balance.ProductPremium);
            var r = paid.CompleteMission(m, stats);
            Assert.AreEqual(0, free.coinsFromWarrant);
            Assert.AreEqual(free.coinsFromScore + free.coinsFromStars + free.coinsFromBonus, r.coinsFromWarrant);
            Assert.AreEqual(free.TotalCoins * 2, r.TotalCoins);
        }

        [Test]
        public void OnlyFreePlayersSeeInterstitials()
        {
            var p = new Profile();
            p.data.missionsSinceAd = Balance.InterstitialEvery;
            Assert.IsTrue(p.ShouldShowInterstitial());
            p.GrantProduct(Balance.ProductPremium);
            Assert.IsFalse(p.ShouldShowInterstitial());

            var q = new Profile();
            q.data.missionsSinceAd = Balance.InterstitialEvery;
            q.GrantProduct(Balance.ProductRemoveAds);
            Assert.IsFalse(q.ShouldShowInterstitial(), "the older ad-free purchase still works");
            Assert.IsFalse(q.IsPremium, "but it is not the full game");
        }

        [Test]
        public void StipendIsOncePerDayAndOnlyForWarrantHolders()
        {
            var p = new Profile();
            Assert.AreEqual(0, p.ClaimStipend(100));
            p.GrantProduct(Balance.ProductPremium);
            long before = p.data.coins;
            Assert.AreEqual(Balance.PremiumDailyStipend, p.ClaimStipend(100));
            Assert.AreEqual(0, p.ClaimStipend(100));
            Assert.IsFalse(p.CanClaimStipend(100));
            Assert.IsTrue(p.CanClaimStipend(101));
            Assert.AreEqual(before + Balance.PremiumDailyStipend, p.data.coins);
        }

        [Test]
        public void PremiumEditionIsTheFullGameWithoutAPurchase()
        {
            Profile.PremiumEdition = true;
            var p = new Profile();
            Assert.IsTrue(p.IsPremium);
            Assert.IsFalse(p.ShouldShowInterstitial());
            Assert.AreEqual(0, p.ContractsBehindWarrant());
        }

        [Test]
        public void ConsumablesStillPayEveryTime()
        {
            var p = new Profile();
            p.GrantProduct("arrowdynamics.coins.purse");
            p.GrantProduct("arrowdynamics.coins.purse");
            Assert.AreEqual(5000, p.data.coins);
            Assert.IsFalse(p.OwnsProduct("arrowdynamics.coins.purse"));
        }

        [Test]
        public void EveryPerkHasAKnownIconAndText()
        {
            var seen = new HashSet<string>();
            foreach (var perk in Balance.PremiumPerks)
            {
                Assert.IsTrue(perk.icon.StartsWith("icon_"));
                Assert.IsNotEmpty(perk.title);
                Assert.IsNotEmpty(perk.detail);
                Assert.IsNotEmpty(perk.free);
                Assert.IsTrue(seen.Add(perk.title), "duplicate perk " + perk.title);
            }
        }
    }
}
