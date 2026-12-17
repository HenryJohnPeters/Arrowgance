using System;
using System.Collections.Generic;
using System.IO;
using ArrowDynamics.Content;
using ArrowDynamics.Core;
using NUnit.Framework;

namespace ArrowDynamics.Tests
{
    public class FlightTests
    {
        private static ArrowFlight Launched(float angle, float speed, ArrowStats? stats = null)
        {
            var f = new ArrowFlight();
            f.Launch(V2.Zero, V2.FromAngle(angle), speed, stats ?? ArrowStats.Default);
            return f;
        }

        private static float RangeOnFlat(float angle, float speed)
        {
            var f = Launched(angle, speed);
            for (int i = 0; i < 4000 && f.alive; i++)
            {
                f.Step(1f / 120f, 1f / 120f, default);
                if (f.pos.y < 0f && f.vel.y < 0f) return f.pos.x;
            }
            return f.pos.x;
        }

        [Test]
        public void LaunchSpeedRisesWithDraw()
        {
            float prev = 0f;
            for (int i = 0; i <= 10; i++)
            {
                float s = ArrowFlight.LaunchSpeed(i / 10f, 34f);
                Assert.GreaterOrEqual(s, prev);
                prev = s;
            }
            Assert.AreEqual(Balance.MinLaunchSpeed, ArrowFlight.LaunchSpeed(0f, 34f), 1e-4);
            Assert.AreEqual(34f, ArrowFlight.LaunchSpeed(1f, 34f), 1e-4);
        }

        [Test]
        public void UnsteeredRangeMatchesTheLevelDesignGuide()
        {
            // docs/LEVEL_DESIGN.md promises roughly 80–90 m at 45° on flat ground at base full draw.
            float range = RangeOnFlat(45f, ArrowStats.Default.maxLaunchSpeed);
            Assert.That(range, Is.InRange(65f, 95f), "45° base range was " + range);
            Assert.Less(RangeOnFlat(20f, 34f), range);
        }

        [Test]
        public void FocusDrainsInRealTimeThenLocksAndRearms()
        {
            var stats = ArrowStats.Default;
            var f = Launched(30f, 30f, stats);
            var hold = new FlightInput { hold = true };
            float real = 0f;
            while (!f.focusLocked && real < 20f)
            {
                f.Step(Balance.FocusTimeScale / 60f, 1f / 60f, hold);
                real += 1f / 60f;
            }
            Assert.IsTrue(f.focusLocked);
            Assert.AreEqual(stats.focusCapacity, real, 0.05f, "a full bar should last its capacity in real seconds");

            // Still holding: no focus while locked, and it regenerates until re-armed.
            for (int i = 0; i < 600 && f.focusLocked; i++) f.Step(1f / 60f, 1f / 60f, hold);
            Assert.IsFalse(f.focusLocked);
            Assert.GreaterOrEqual(f.Focus01, Balance.FocusRearm - 0.01f);
        }

        [Test]
        public void SteeringTurnsTowardsTheDragAndBleedsSpeed()
        {
            var f = Launched(0f, 30f);
            var input = new FlightInput { hold = true, steer = new V2(0f, 1f) };
            for (int i = 0; i < 30; i++) f.Step(Balance.FocusTimeScale / 60f, 1f / 60f, input);
            Assert.Greater(f.HeadingDeg, 40f, "half a second of full up-steer should turn the arrow well upward");
            Assert.Less(f.Speed, 30f);
        }

        [Test]
        public void AShortDragSteersAlmostAsHardAsAFullOne()
        {
            var full = Launched(0f, 30f);
            var half = Launched(0f, 30f);
            var fullIn = new FlightInput { hold = true, steer = new V2(0f, 1f) };
            var halfIn = new FlightInput { hold = true, steer = new V2(0f, 0.3f) };
            for (int i = 0; i < 12; i++)
            {
                full.Step(Balance.FocusTimeScale / 60f, 1f / 60f, fullIn);
                half.Step(Balance.FocusTimeScale / 60f, 1f / 60f, halfIn);
            }
            Assert.Greater(half.HeadingDeg, full.HeadingDeg * 0.8f, "a thumb a third of the way to the ring should turn nearly as fast as a full drag");
        }

        [Test]
        public void SteeringSettlesOnTheDragHeadingWithoutOvershoot()
        {
            var f = Launched(0f, 30f);
            var input = new FlightInput { hold = true, steer = V2.FromAngle(50f, 1f) };
            float peak = 0f;
            for (int i = 0; i < 90; i++)
            {
                f.Step(Balance.FocusTimeScale / 60f, 1f / 60f, input);
                peak = Math.Max(peak, f.HeadingDeg);
            }
            Assert.LessOrEqual(peak, 50.01f, "the arrow should never swing past where the thumb points");
            Assert.AreEqual(50f, f.HeadingDeg, 1f, "after a second and a half it should be flying where the thumb points");
        }

        [Test]
        public void NoSteeringWithoutFocus()
        {
            var a = Launched(10f, 30f);
            var b = Launched(10f, 30f);
            var exhausted = new FlightInput { hold = false, steer = new V2(0f, 1f) };
            for (int i = 0; i < 60; i++) { a.Step(1f / 60f, 1f / 60f, default); b.Step(1f / 60f, 1f / 60f, exhausted); }
            Assert.AreEqual(a.pos.x, b.pos.x, 1e-4);
            Assert.AreEqual(a.pos.y, b.pos.y, 1e-4);
        }

        [Test]
        public void PredictionMatchesTheUnsteeredSimulation()
        {
            var buf = new V2[40];
            ArrowFlight.Predict(V2.Zero, V2.FromAngle(35f, 30f), V2.Zero, 0.05f, buf);
            var f = Launched(35f, 30f);
            for (int i = 0; i < 39; i++) f.Step(0.05f, 0.05f, default);
            Assert.AreEqual(buf[39].x, f.pos.x, 0.05f);
            Assert.AreEqual(buf[39].y, f.pos.y, 0.05f);
        }

        [Test]
        public void FlightEndsAfterTheSafetyCap()
        {
            var f = Launched(89f, 70f);
            int steps = 0;
            while (f.alive && steps++ < 100000) f.Step(0.05f, 0.05f, default);
            Assert.IsFalse(f.alive);
        }
    }

    public class ImpactTests
    {
        [Test]
        public void GlassShattersAndTheArrowCarriesOn()
        {
            var o = Impact.OnSurface(Mat.Glass, 30f, 80f, 0.2f, ArrowType.Standard, 1f, false, false);
            Assert.AreEqual(ImpactKind.Shatter, o.kind);
            Assert.Greater(o.speedFactor, 0.8f);
        }

        [Test]
        public void ShallowMetalRicochetsSquareMetalDoesNot()
        {
            Assert.AreEqual(ImpactKind.Ricochet, Impact.OnSurface(Mat.Metal, 30f, 20f, 1f, ArrowType.Standard, 1f, false, true).kind);
            Assert.AreNotEqual(ImpactKind.Ricochet, Impact.OnSurface(Mat.Metal, 30f, 85f, 1f, ArrowType.Standard, 1f, false, true).kind);
        }

        [Test]
        public void TerrainIsNeverPierced()
        {
            foreach (Mat m in Enum.GetValues(typeof(Mat)))
            {
                if (m == Mat.Glass) continue;
                var o = Impact.OnSurface(m, 70f, 89f, 10f, ArrowType.Pierce, 3f, false, true);
                Assert.AreNotEqual(ImpactKind.Pierce, o.kind, m.ToString());
            }
        }

        [Test]
        public void HelmetStopsABaseArrowButNotAPilum()
        {
            var std = Impact.OnActor(BodyPart.Head, true, false, 30f, 85f, ArrowType.Standard, 1f);
            Assert.That(std.kind, Is.EqualTo(ImpactKind.Deflect).Or.EqualTo(ImpactKind.Ricochet));
            Assert.Less(std.damage, 10f, "a helmet should save a knight from a standard arrow");
            var pilum = Impact.OnActor(BodyPart.Head, true, false, 30f, 85f, ArrowType.Pierce, 1f);
            Assert.GreaterOrEqual(pilum.damage, 20f);
        }

        [Test]
        public void UnarmouredPeopleDropToOneReasonableArrow()
        {
            float hp = ActorCatalog.Get("med_guard").hp;
            Assert.GreaterOrEqual(Impact.OnActor(BodyPart.Torso, false, false, 22f, 80f, ArrowType.Standard, 1f).damage, hp);
            Assert.GreaterOrEqual(Impact.OnActor(BodyPart.Limb, false, false, 30f, 80f, ArrowType.Standard, 1f).damage, hp * 0.9f);
        }

        [Test]
        public void AFastBaseArrowPassesThroughOneUnarmouredPerson()
        {
            var o = Impact.OnActor(BodyPart.Torso, false, false, ArrowStats.Default.maxLaunchSpeed, 85f, ArrowType.Standard, ArrowStats.Default.penetration);
            Assert.AreEqual(ImpactKind.Pierce, o.kind);
        }

        [Test]
        public void HeavyThingsDroppedFourMetresFlattenKnights()
        {
            float speed = (float)Math.Sqrt(2 * Balance.Gravity * 4f);
            float dmg = Impact.CrushDamage(speed, 6f * 2.6f * 1.2f, true) * 0.7f; // chandelier-ish mass, armour factor
            Assert.GreaterOrEqual(dmg, ActorCatalog.Get("med_knight").hp);
            Assert.AreEqual(0f, Impact.CrushDamage(1f, 100f, true));
        }

        [Test]
        public void BlastFallsOffToNothingAtTheRadius()
        {
            Assert.Greater(Impact.BlastDamage(0f, 4f), 40f);
            Assert.AreEqual(0f, Impact.BlastDamage(4f, 4f));
            Assert.Greater(Impact.BlastDamage(1f, 4f), Impact.BlastDamage(3f, 4f));
        }
    }

    public class ScoringTests
    {
        private static KillInfo Kill(Cause c, bool head = false, DamageKind kind = DamageKind.Arrow, ActorRole role = ActorRole.Target)
            => new KillInfo { basePoints = 100, role = role, headshot = head, kind = kind, cause = c, worldPos = new V2(1, 1) };

        [Test]
        public void HeadshotsMultiKillsAndChainsAreRecognised()
        {
            var s = new ScoreKeeper();
            var events = new List<ScoreEvent>();
            s.Scored += events.Add;
            var shot = s.BeginShot(ArrowType.Standard);
            s.OnKill(Kill(shot, true));
            s.OnKill(Kill(shot.Next().Next(), false, DamageKind.Crush));
            Assert.AreEqual(1, s.stats.headshots);
            Assert.AreEqual(2, s.stats.bestMultiKill);
            Assert.AreEqual(2, s.stats.bestChain);
            Assert.AreEqual(1, s.stats.environmentKills);
            StringAssert.Contains("Headshot", events[0].label);
            StringAssert.Contains("Chain x2", events[1].label);
            Assert.AreEqual(2, events[1].tier);
        }

        [Test]
        public void BystandersCostPointsAndNeverCountAsKills()
        {
            var s = new ScoreKeeper();
            var c = s.BeginShot(ArrowType.Standard);
            s.OnKill(Kill(c, false, DamageKind.Arrow, ActorRole.Civilian));
            Assert.AreEqual(0, s.stats.kills);
            Assert.AreEqual(1, s.stats.civiliansHarmed);
            Assert.AreEqual(0, s.stats.score, "score never goes negative");
        }

        [Test]
        public void KillsFromAnEarlierShotDoNotCountTowardsThisMultiKill()
        {
            var s = new ScoreKeeper();
            var first = s.BeginShot(ArrowType.Standard);
            s.BeginShot(ArrowType.Standard);
            s.OnKill(Kill(first.Next()));
            s.OnKill(Kill(first.Next()));
            Assert.AreEqual(1, s.stats.bestMultiKill);
        }

        [Test]
        public void EveryOptionalKindHasADescription()
        {
            foreach (OptKind k in Enum.GetValues(typeof(OptKind)))
                Assert.IsFalse(string.IsNullOrEmpty(Objectives.Describe(new OptionalDef { kind = k, n = 2 })), k.ToString());
        }
    }

    public class ProgressionTests
    {
        [OneTimeSetUp]
        public void Load() => ContentRegistry.EnsureLoaded();

        [Test]
        public void TheLaunchCampaignHasSixErasAndEveryEraTwentyEndingInABoss()
        {
            int launch = 0, premium = 0;
            foreach (var era in EraCatalog.All)
            {
                Assert.AreEqual(20, era.Missions.Length, era.id);
                Assert.AreEqual(MissionType.Boss, era.Missions[19].type, era.id);
                if (era.Premium) premium++; else launch++;
            }
            Assert.AreEqual(6, launch, "the launch campaign");
            Assert.GreaterOrEqual(premium, 1, "The Extended Warranty");
            Assert.AreEqual(20 * EraCatalog.All.Count, EraCatalog.TotalMissions);
            Assert.AreEqual(120, new Profile().OwnedMissionCount, "a new player owns the launch campaign only");
        }

        [Test]
        public void PremiumErasFollowTheLaunchCampaignOnTheirOwnTrack()
        {
            var all = EraCatalog.All;
            bool seenPremium = false;
            foreach (var era in all)
            {
                if (era.Premium) { seenPremium = true; Assert.AreEqual(Balance.PackWarranty, era.pack, era.id); }
                else Assert.IsFalse(seenPremium, era.id + " is a launch era listed after a premium one");
                var next = EraCatalog.Next(era.id);
                if (next != null) Assert.AreEqual(era.Premium, next.Premium, era.id + " chains across tracks");
            }
            Assert.AreSame(all[0], EraCatalog.FirstLaunchEra);
            Assert.IsNull(EraCatalog.Next(EraCatalog.LastLaunchEra.id), "the story ends at the launch campaign's last boss");
            Assert.IsNull(EraCatalog.Previous(EraCatalog.Get("egypt")), "Pyramid Schemes opens the premium track");
        }

        [Test]
        public void PremiumErasNeedThePackAndTheFirstBoss()
        {
            var egypt = EraCatalog.Get("egypt");
            var first = EraCatalog.FirstLaunchEra;

            var p = new Profile();
            Assert.IsFalse(p.Owns(egypt));
            Assert.IsFalse(p.OwnsProduct(Balance.ProductWarranty));
            p.GrantProduct(Balance.ProductWarranty);
            Assert.IsTrue(p.OwnsProduct(Balance.ProductWarranty));
            Assert.IsTrue(p.Owns(egypt));
            Assert.AreEqual(140, p.OwnedMissionCount);
            Assert.IsFalse(p.IsEraUnlocked(egypt), "the pack alone does not open it");
            Assert.IsFalse(p.IsMissionUnlocked(egypt.Missions[0]));
            foreach (var m in first.Missions) p.CompleteMission(m, new MissionStats { score = 1000 });
            Assert.IsTrue(p.IsEraUnlocked(egypt));
            Assert.IsTrue(p.IsMissionUnlocked(egypt.Missions[0]));
            Assert.IsFalse(p.IsMissionUnlocked(egypt.Missions[1]));

            // Beating the first boss without the pack opens only the next launch era.
            var q = new Profile();
            foreach (var m in first.Missions) q.CompleteMission(m, new MissionStats { score = 1000 });
            Assert.IsFalse(q.IsEraUnlocked(egypt));
            Assert.AreEqual(EraCatalog.Next(first.id).Missions[0], q.Frontier());
        }

        [Test]
        public void TheFrontierSkipsErasThePlayerCannotPlay()
        {
            var egypt = EraCatalog.Get("egypt");
            var p = new Profile();
            p.GrantProduct(Balance.ProductWarranty);
            // Every launch era beaten: the frontier moves on to the premium track rather than stopping.
            foreach (var era in EraCatalog.All)
                if (!era.Premium)
                    foreach (var m in era.Missions) p.CompleteMission(m, new MissionStats { score = 1000 });
            Assert.AreEqual(egypt.Missions[0], p.Frontier());
        }

        [Test]
        public void DailyNeverPicksAnEraThePlayerNoLongerOwns()
        {
            var egypt = EraCatalog.Get("egypt");
            var p = new Profile();
            p.GrantProduct(Balance.ProductWarranty);
            foreach (var m in EraCatalog.FirstLaunchEra.Missions) p.CompleteMission(m, new MissionStats());
            foreach (var m in egypt.Missions) p.CompleteMission(m, new MissionStats());
            bool sawEgypt = false;
            for (int day = 0; day < 200; day++) sawEgypt |= DailyChallenge.For(day, p).mission.eraId == "egypt";
            Assert.IsTrue(sawEgypt, "owned premium contracts are in the daily pool");

            // A refunded pack, or one not yet restored on a new device.
            p.data.unlocks.Remove(Balance.PackWarranty);
            var q = new Profile(p.data);
            Assert.IsFalse(q.Owns(egypt));
            for (int day = 0; day < 200; day++) Assert.AreNotEqual("egypt", DailyChallenge.For(day, q).mission.eraId);
        }

        [Test]
        public void PremiumBowsAreSidegradesAndEarnedTrailsAreNotForSale()
        {
            var magrail = Balance.Bow("magrail");
            foreach (var era in EraCatalog.All)
            {
                if (!era.Premium || era.rewardBow == null) continue;
                var b = Balance.Bow(era.rewardBow);
                Assert.AreEqual(era.id, b.era);
                Assert.LessOrEqual(b.power, magrail.power, b.id);
                Assert.LessOrEqual(b.penetration, magrail.penetration, b.id);
                Assert.LessOrEqual(b.quiver, 2, b.id);
                Assert.IsTrue(b.power < 1f || b.steering < 1f || b.focus < 1f || b.regen < 1f || b.penetration < 1f, b.id + " has no drawback");
            }

            var p = new Profile();
            p.AddCoins(1000000);
            Assert.IsNotNull(Balance.Trail("sandstorm").earnedBy);
            Assert.IsFalse(p.BuyCosmetic("trail:sandstorm"));
            Assert.IsFalse(p.IsUnlocked("trail:sandstorm"));
            Assert.IsTrue(EraCatalog.Get("egypt").rewards.ContainsValue("trail:sandstorm"));
        }

        [Test]
        public void EveryMissionValidates()
        {
            var failures = new List<string>();
            var titles = new HashSet<string>();
            foreach (var era in EraCatalog.All)
                foreach (var m in era.Missions)
                {
                    var r = LevelValidator.Validate(m, era);
                    foreach (var e in r.errors) failures.Add(m.id + ": " + e);
                    if (!titles.Add(m.title)) failures.Add(m.id + ": duplicate title '" + m.title + "'");
                }
            Assert.IsEmpty(failures, string.Join("\n", failures.ToArray()));
        }

        [Test]
        public void BallsTouchingOnASlopeDoNotCountAsOverlapping()
        {
            MissionDef Pile(float gap)
            {
                var b = new MissionBuilder("Pile", MissionType.Sabotage).Size(40, 30).Archer(2, 4);
                b.Ground(-10, 4, 50, 4);
                b.Ball(Mat.Wood, 20f, 4f, 0.6f);
                // Up and to the left, like a log pile on a slope: boxes overlap, circles may not.
                float d = 1.2f + gap;
                b.Ball(Mat.Wood, 20f - d * 0.89f, 4f + d * 0.45f, 0.6f);
                return b.Build();
            }
            var era = EraCatalog.All[0];
            Assert.IsFalse(LevelValidator.Validate(Pile(0.01f), era).errors.Exists(e => e.Contains("overlap")), "touching balls flagged");
            Assert.IsTrue(LevelValidator.Validate(Pile(-0.3f), era).errors.Exists(e => e.Contains("overlap")), "overlapping balls missed");
        }

        [Test]
        public void EraRewardsAndBowsAreRealUnlocks()
        {
            foreach (var era in EraCatalog.All)
            {
                foreach (var kv in era.rewards)
                {
                    Assert.IsTrue(Balance.IsKnownUnlock(kv.Value), era.id + " reward " + kv.Value);
                    Assert.That(kv.Key, Is.InRange(1, 19));
                }
                if (era.rewardBow != null) Assert.IsTrue(Balance.IsKnownUnlock("bow:" + era.rewardBow));
            }
        }

        [Test]
        public void ErasOpenOnlyAfterThePreviousBoss()
        {
            var p = new Profile();
            var eras = EraCatalog.All;
            Assert.IsTrue(p.IsEraUnlocked(eras[0]));
            Assert.IsFalse(p.IsEraUnlocked(eras[1]));
            Assert.IsTrue(p.IsMissionUnlocked(eras[0].Missions[0]));
            Assert.IsFalse(p.IsMissionUnlocked(eras[0].Missions[1]));
            foreach (var m in eras[0].Missions) p.CompleteMission(m, new MissionStats { score = 1000 });
            Assert.IsTrue(p.IsEraUnlocked(eras[1]));
            Assert.AreEqual(eras[1].Missions[0], p.Frontier());
            Assert.IsTrue(p.IsUnlocked("bow:" + eras[0].rewardBow));
        }

        [Test]
        public void StarsAreBankedOnceAndCoinsPaidForNewStarsOnly()
        {
            var p = new Profile();
            var m = EraCatalog.All[0].Missions[0];
            var first = p.CompleteMission(m, new MissionStats { score = 2000, arrowsFired = 1 });
            Assert.IsTrue(first.firstClear);
            long coins = p.data.coins;
            var again = p.CompleteMission(m, new MissionStats { score = 100, arrowsFired = 9 });
            Assert.AreEqual(0, again.newStars);
            Assert.AreEqual(first.stars, p.Stars(m.id), "a worse run never loses stars");
            Assert.AreEqual(2000, p.Record(m.id).bestScore);
            Assert.Greater(p.data.coins, coins - 1);
        }

        [Test]
        public void UpgradesCostCoinAndStopAtMax()
        {
            var p = new Profile();
            Assert.IsFalse(p.BuyUpgrade(UpgradeTrack.Power));
            p.AddCoins(1000000);
            var u = Balance.Upgrade(UpgradeTrack.Power);
            for (int i = 0; i < u.MaxLevel; i++) Assert.IsTrue(p.BuyUpgrade(UpgradeTrack.Power));
            Assert.IsFalse(p.BuyUpgrade(UpgradeTrack.Power));
            Assert.AreEqual(-1, p.UpgradeCost(UpgradeTrack.Power));
            Assert.AreEqual(u.values[u.MaxLevel], p.ArrowStats().maxLaunchSpeed, 1e-3);
        }

        [Test]
        public void QuiverPutsStandardArrowsFirstAndRespectsSlots()
        {
            var p = new Profile();
            p.Unlock("arrow:fire"); p.Unlock("arrow:split");
            p.SetLoadout(new List<string> { "fire", "split", "pierce" });
            Assert.AreEqual(1, p.data.loadout.Count, "one slot at base, and pierce is not owned");
            var q = p.BuildQuiver(EraCatalog.All[0].Missions[0]);
            Assert.AreEqual(ArrowType.Standard, q[0]);
            Assert.AreEqual(ArrowType.Fire, q[q.Count - 1]);
        }

        [Test]
        public void SanitiseRepairsDamagedSaves()
        {
            var d = new SaveData { missions = null, upgrades = new[] { 99, -3 }, coins = -5, settings = null, bow = "nonsense", stats = null, flags = null, unlocks = null, loadout = null, achievements = null };
            var p = new Profile(d);
            Assert.AreEqual(Balance.Upgrades.Length, p.data.upgrades.Length);
            Assert.AreEqual(Balance.Upgrades[0].MaxLevel, p.data.upgrades[0]);
            Assert.AreEqual(0, p.data.upgrades[1]);
            Assert.AreEqual(0, p.data.coins);
            Assert.AreEqual("yew", p.data.bow);
            Assert.IsNotNull(p.data.settings);
        }

        [Test]
        public void CosmeticsCannotBeBoughtTwiceOrForFreeIfPremium()
        {
            var p = new Profile();
            p.AddCoins(100000);
            Assert.IsTrue(p.BuyCosmetic("outfit:forester"));
            Assert.IsFalse(p.BuyCosmetic("outfit:forester"));
            Assert.IsFalse(p.BuyCosmetic("outfit:plague"));
            p.GrantProduct(Balance.ProductWardrobe);
            Assert.IsTrue(p.IsUnlocked("outfit:plague"));
        }

        [Test]
        public void DailyIsDeterministicAndOnlyUsesBeatenMissions()
        {
            var p = new Profile();
            Assert.IsNull(DailyChallenge.For(100, p));
            foreach (var m in EraCatalog.All[0].Missions) p.CompleteMission(m, new MissionStats());
            var a = DailyChallenge.For(1234, p);
            var b = DailyChallenge.For(1234, p);
            Assert.AreEqual(a.mission.id, b.mission.id);
            Assert.AreEqual(a.modifier, b.modifier);
            Assert.IsTrue(p.IsCompleted(a.mission.id));
            Assert.IsNull(a.mission.tutorial);
            DailyChallenge.MarkDone(p, 1234);
            DailyChallenge.MarkDone(p, 1235);
            Assert.AreEqual(2, p.data.dailyStreak);
        }
    }

    public class DecorTests
    {
        private static MissionBuilder Flat()
        {
            var m = new MissionBuilder("Decor Test", MissionType.Assassination).Size(80, 40);
            m.FlatGround(5f);
            m.Block(Mat.Stone, 40, 5, 44, 20);           // a wall
            return m;
        }

        [Test]
        public void FloatingSceneryIsDroppedToTheGround()
        {
            var m = Flat();
            m.Decor("bush", 20, 12);                        // seven metres up in the air
            var def = m.Build();
            var bush = def.decor[0];
            Assert.AreEqual(5f + 0.6f, bush.pos.y, 0.15f, "bush should rest on the ground at y = 5");
            Assert.IsEmpty(DecorRules.Problems(def));
        }

        [Test]
        public void WallPiecesMoveOntoTheNearestWallOrAreRemoved()
        {
            var m = Flat();
            m.Decor("mosaic", 36, 12);                      // in open air, a few metres from the wall
            m.Decor("cave_painting", 10, 30);               // in the sky with no wall anywhere near
            var def = m.Build();
            Assert.AreEqual(1, def.decor.Count, "the painting with nowhere to go is removed");
            Assert.AreEqual("mosaic", def.decor[0].skin);
            Assert.That(def.decor[0].pos.x, Is.InRange(40f, 44f), "the mosaic hangs on the wall");
            Assert.IsEmpty(DecorRules.Problems(def));
        }

        [Test]
        public void SettlingCanBeTurnedOffToAuditAuthoredData()
        {
            MissionBuilder.AutoSettleDecor = false;
            try
            {
                var m = Flat();
                m.Decor("bush", 20, 12);
                Assert.IsNotEmpty(DecorRules.Problems(m.Build()));
            }
            finally { MissionBuilder.AutoSettleDecor = true; }
        }
    }

    public class UtilTests
    {
        [Test]
        public void TriangulationCoversTheWholePolygon()
        {
            var rng = new Rng(7);
            for (int trial = 0; trial < 50; trial++)
            {
                // A random ground polyline closed underneath, like level terrain.
                var pts = new List<V2>();
                float x = 0f;
                for (int i = 0; i < 12; i++) { pts.Add(new V2(x, 5f + rng.Range(-3f, 3f))); x += rng.Range(1f, 6f); }
                pts.Add(new V2(x, -8f)); pts.Add(new V2(0f, -8f));
                var poly = pts.ToArray();
                int[] tris = Triangulator.Triangulate(poly);
                Assert.AreEqual((poly.Length - 2) * 3, tris.Length);
                float area = 0f;
                for (int i = 0; i < tris.Length; i += 3)
                    area += Math.Abs(V2.Cross(poly[tris[i + 1]] - poly[tris[i]], poly[tris[i + 2]] - poly[tris[i]])) * 0.5f;
                Assert.AreEqual(Math.Abs(Geometry.SignedArea(poly)), area, 0.01f);
            }
        }

        [Test]
        public void GifRoundTrips()
        {
            const int w = 23, h = 11;
            var frames = new List<byte[]>();
            var rng = new Rng(3);
            for (int f = 0; f < 3; f++)
            {
                var idx = new byte[w * h];
                for (int i = 0; i < idx.Length; i++) idx[i] = (byte)(f == 0 ? rng.Range(0, 252) : (i / 7) % 252);
                frames.Add(idx);
            }
            var ms = new MemoryStream();
            var gif = new GifEncoder(ms, w, h);
            foreach (var f in frames) gif.AddFrame(f, 6);
            gif.Finish();
            var decoded = GifTestDecoder.Decode(ms.ToArray(), out int dw, out int dh);
            Assert.AreEqual(w, dw); Assert.AreEqual(h, dh);
            Assert.AreEqual(frames.Count, decoded.Count);
            for (int f = 0; f < frames.Count; f++) CollectionAssert.AreEqual(frames[f], decoded[f], "frame " + f);
        }

        [Test]
        public void QuantiseFlipsRowsAndKeepsPrimaries()
        {
            var src = new ushort[2 * 2];
            src[0] = 0xF800; src[1] = 0xF800; // bottom row red
            src[2] = 0x001F; src[3] = 0x001F; // top row blue
            var dst = new byte[4];
            GifEncoder.Quantise565(src, dst, 2, 2);
            var pal = GifEncoder.BuildPalette();
            Assert.AreEqual(0, pal[dst[0] * 3]); Assert.AreEqual(255, pal[dst[0] * 3 + 2]); // first output row is blue
            Assert.AreEqual(255, pal[dst[2] * 3]); Assert.AreEqual(0, pal[dst[2] * 3 + 2]);
        }
    }

    /// <summary>Just enough GIF decoding to check the encoder.</summary>
    internal static class GifTestDecoder
    {
        public static List<byte[]> Decode(byte[] b, out int w, out int h)
        {
            if (b[0] != 'G' || b[1] != 'I' || b[2] != 'F') throw new InvalidDataException("not a GIF");
            w = b[6] | (b[7] << 8); h = b[8] | (b[9] << 8);
            int p = 13 + ((b[10] & 0x80) != 0 ? 3 * (1 << ((b[10] & 7) + 1)) : 0);
            var frames = new List<byte[]>();
            while (p < b.Length)
            {
                byte tag = b[p++];
                if (tag == 0x3B) break;
                if (tag == 0x21) { p++; while (b[p] != 0) p += b[p] + 1; p++; continue; }
                if (tag != 0x2C) throw new InvalidDataException("bad block " + tag);
                p += 9;
                int min = b[p++];
                var data = new List<byte>();
                while (b[p] != 0) { int n = b[p++]; for (int i = 0; i < n; i++) data.Add(b[p++]); }
                p++;
                frames.Add(Lzw(data.ToArray(), min, w * h));
            }
            return frames;
        }

        private static byte[] Lzw(byte[] data, int min, int count)
        {
            int clear = 1 << min, eoi = clear + 1, size = min + 1, next = eoi + 1;
            var dict = new List<byte[]>();
            void Reset() { dict.Clear(); for (int i = 0; i < clear; i++) dict.Add(new[] { (byte)i }); dict.Add(null); dict.Add(null); size = min + 1; next = eoi + 1; }
            Reset();
            var outp = new List<byte>(count);
            int bits = 0, buf = 0, pos = 0;
            byte[] prev = null;
            while (true)
            {
                while (bits < size && pos < data.Length) { buf |= data[pos++] << bits; bits += 8; }
                if (bits < size) break;
                int code = buf & ((1 << size) - 1); buf >>= size; bits -= size;
                if (code == clear) { Reset(); prev = null; continue; }
                if (code == eoi) break;
                byte[] entry;
                if (code < dict.Count && dict[code] != null) entry = dict[code];
                else { entry = new byte[prev.Length + 1]; Array.Copy(prev, entry, prev.Length); entry[prev.Length] = prev[0]; }
                outp.AddRange(entry);
                if (prev != null && next < 4096)
                {
                    var n = new byte[prev.Length + 1]; Array.Copy(prev, n, prev.Length); n[prev.Length] = entry[0];
                    dict.Add(n); next++;
                    if (next == (1 << size) && size < 12) size++;
                }
                prev = entry;
            }
            return outp.ToArray();
        }
    }

    public class CreditTests
    {
        [Test]
        public void AftershocksCreditNearbyRecentDeathsOnly()
        {
            var a = new Aftershocks();
            var shot = new Cause { shot = 2, links = 1 };
            a.Note(new V2(10, 5), 2f, shot, 3f);
            a.Note(new V2(40, 5), 2f, Cause.None, 3f);                       // ambient: ignored
            var c = a.Near(new V2(14, 5), 5f);
            Assert.AreEqual(2, c.shot);
            Assert.AreEqual(2, c.links, "one link further down the chain");
            Assert.IsFalse(a.Near(new V2(30, 5), 5f).IsPlayer, "too far away");
            Assert.IsFalse(a.Near(new V2(14, 5), 3f + Aftershocks.Window + 0.1f).IsPlayer, "too long ago");
            Assert.IsFalse(a.Near(new V2(40, 5), 4f).IsPlayer);
        }

        [Test]
        public void BigAnimalsStandTheirGround()
        {
            Assert.AreEqual(7f, Impact.KnockdownImpulse(1f));
            Assert.Greater(Impact.KnockdownImpulse(2.6f), 16f, "a mammoth is never bowled over by a falling weight");
            Assert.IsTrue(Impact.Upends(0.5f, 1f), "anything rolling underfoot upends a man");
            Assert.IsFalse(Impact.Upends(3f, 2.6f), "a rock between a mammoth's legs does not");
            Assert.IsTrue(Impact.Upends(40f, 2.6f));
        }
    }
}
