using CharacterKit.Boss;
using NUnit.Framework;

namespace CharacterKit.Tests
{
    public class BossBrainTests
    {
        private const float MinScore = 0.15f;
        private const float RepeatPenalty = 0.5f;

        // Gerçek bir boss gerekmez: sahte saldırılar boss parametresini kullanmaz, null verilebilir.
        private class FakeAttack : IAttackStrategy
        {
            public float ScoreValue;
            public bool Usable;

            public FakeAttack(string name, BossAttackType type, float score, bool usable = true)
            {
                Name = name;
                Type = type;
                ScoreValue = score;
                Usable = usable;
            }

            public string Name { get; }
            public BossAttackType Type { get; }

            public bool CanUse(BossBase boss) => Usable;
            public float Score(BossBase boss) => ScoreValue;
            public void Begin(BossBase boss) { }
            public bool Tick(BossBase boss, float deltaTime) => true;
            public void End(BossBase boss) { }
        }

        private static BossBrain CreateBrain(params FakeAttack[] attacks)
        {
            return new BossBrain(attacks, MinScore, RepeatPenalty);
        }

        [Test]
        public void Decide_PicksTheHighestScoringAttack()
        {
            var low = new FakeAttack("Low", BossAttackType.Swing, 0.4f);
            var high = new FakeAttack("High", BossAttackType.Charge, 0.9f);

            Assert.AreSame(high, CreateBrain(low, high).Decide(null));
        }

        [Test]
        public void Decide_IgnoresUnusableAttackEvenWithTopScore()
        {
            var blocked = new FakeAttack("Blocked", BossAttackType.Swing, 1f, usable: false);
            var available = new FakeAttack("Available", BossAttackType.Charge, 0.3f);

            Assert.AreSame(available, CreateBrain(blocked, available).Decide(null));
        }

        [Test]
        public void Decide_ReturnsNullWhenNothingReachesTheMinimumScore()
        {
            var weak = new FakeAttack("Weak", BossAttackType.Swing, 0.1f);

            Assert.IsNull(CreateBrain(weak).Decide(null));
        }

        [Test]
        public void Decide_PenalizesRepeatingTheLastAttack()
        {
            var a = new FakeAttack("A", BossAttackType.Swing, 0.8f);
            var b = new FakeAttack("B", BossAttackType.Charge, 0.7f);
            BossBrain brain = CreateBrain(a, b);

            Assert.AreSame(a, brain.Decide(null)); // 0.8 > 0.7
            Assert.AreSame(b, brain.Decide(null)); // A: 0.4, B: 0.7
            Assert.AreSame(a, brain.Decide(null)); // A: 0.8, B: 0.35
        }

        [Test]
        public void Decide_AppliesAttackWeights()
        {
            var swing = new FakeAttack("Swing", BossAttackType.Swing, 0.5f);
            var charge = new FakeAttack("Charge", BossAttackType.Charge, 0.9f);
            BossBrain brain = CreateBrain(swing, charge);

            brain.SetWeight(BossAttackType.Charge, 0f);

            Assert.AreSame(swing, brain.Decide(null));
        }

        [Test]
        public void ResetWeights_RestoresTheDefaults()
        {
            var charge = new FakeAttack("Charge", BossAttackType.Charge, 0.9f);
            BossBrain brain = CreateBrain(charge);

            brain.SetWeight(BossAttackType.Charge, 0f);
            brain.ResetWeights();

            Assert.AreSame(charge, brain.Decide(null));
        }

        [Test]
        public void Decide_RecordsEvaluationsForTheOverlay()
        {
            var usable = new FakeAttack("Usable", BossAttackType.Swing, 0.6f);
            var blocked = new FakeAttack("Blocked", BossAttackType.Charge, 0.9f, usable: false);
            BossBrain brain = CreateBrain(usable, blocked);

            brain.Decide(null);

            Assert.AreEqual(2, brain.Evaluations.Count);
            Assert.IsTrue(brain.Evaluations[0].IsUsable);
            Assert.AreEqual(0.6f, brain.Evaluations[0].Score, 0.0001f);
            Assert.IsFalse(brain.Evaluations[1].IsUsable);
            Assert.AreEqual(0f, brain.Evaluations[1].Score, 0.0001f);
            Assert.AreEqual("Usable", brain.LastChosenName);
        }
    }
}