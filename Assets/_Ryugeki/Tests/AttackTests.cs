using NUnit.Framework;
using Ryugeki.Combat;
using Ryugeki.Controls;

namespace Ryugeki.Tests
{
    /// <summary>Checks frame data, hit levels and blocking.</summary>
    public class AttackTests
    {
        private const InputButtons None = InputButtons.None;

        // Fighter 2 stands on the right, so its "back" is Right.
        private const InputButtons StandBlock = InputButtons.Right;
        private const InputButtons LowBlock = InputButtons.Right | InputButtons.Down;
        private const InputButtons Crouch = InputButtons.Down;

        private AttackMove[] moves;
        private CombatSimulation sim;

        [SetUp]
        public void SetUp()
        {
            moves = DefaultMoves.Create();
            sim = new CombatSimulation(
                new FighterConfig(new MovementSettings(), moves, 180),
                new FighterConfig(new MovementSettings(), DefaultMoves.Create(), 180));
            PlaceApart(10000);
        }

        private void PlaceApart(int distance)
        {
            sim.Reset();
            sim.Fighter1.X = -distance / 2;
            sim.Fighter2.X = distance / 2;
        }

        private static InputButtons InputFor(AttackMove move) =>
            move.needsDown ? move.button | InputButtons.Down : move.button;

        /// <summary>Fighter 1 does the move while fighter 2 holds an input. Returns the tick that connected.</summary>
        private int Attack(AttackMove move, InputButtons defence)
        {
            sim.Step(None, defence & InputButtons.Down); // Let a crouching defender get down first.
            for (int tick = 1; tick <= move.TotalTicks; tick++)
            {
                // Block only just in time, so the defender doesn't walk out of range.
                InputButtons input2 = tick >= move.startup ? defence : defence & InputButtons.Down;
                sim.Step(tick == 1 ? InputFor(move) : None, input2);
                if (sim.Fighter2.HitCount > 0) return tick;
            }
            return -1;
        }

        [Test]
        public void EveryMoveHitsOnItsStartupTickForItsDamage([Range(0, 7)] int index)
        {
            Assert.AreEqual(moves[index].startup, Attack(moves[index], None));
            Assert.AreEqual(HitResult.Hit, sim.Fighter2.LastResult);
            Assert.AreEqual(180 - moves[index].damage, sim.Fighter2.Health);
        }

        [Test]
        public void EveryMoveIsBlockedOnlyByTheRightGuard([Range(0, 7)] int index)
        {
            AttackMove move = moves[index];
            Attack(move, StandBlock);
            Assert.AreEqual(move.hitLevel == HitLevel.Low ? HitResult.Hit : HitResult.Blocked, sim.Fighter2.LastResult);

            PlaceApart(10000);
            Attack(move, LowBlock);
            HitResult expected = move.hitLevel == HitLevel.Low ? HitResult.Blocked
                : move.hitLevel == HitLevel.Mid ? HitResult.Hit
                : HitResult.None;
            Assert.AreEqual(expected, sim.Fighter2.LastResult);
        }

        [Test]
        public void HighAttacksMissACrouchingFighter()
        {
            Assert.AreEqual(-1, Attack(moves[0], Crouch));
            Assert.AreEqual(180, sim.Fighter2.Health);
        }

        [Test]
        public void AttacksMissOutOfRange()
        {
            PlaceApart(30000);
            Assert.AreEqual(-1, Attack(moves[3], None));
        }

        [Test]
        public void AdvantageMatchesTheFrameData([Range(0, 7)] int index, [Values(false, true)] bool blocked)
        {
            AttackMove move = moves[index];
            InputButtons defence = !blocked ? None : move.hitLevel == HitLevel.Low ? LowBlock : StandBlock;
            Attack(move, defence);
            Assert.AreEqual(blocked ? HitResult.Blocked : HitResult.Hit, sim.Fighter2.LastResult);

            int free1 = -1, free2 = -1;
            for (int tick = 1; tick <= 100 && (free1 < 0 || free2 < 0); tick++)
            {
                sim.Step(None, None);
                if (free1 < 0 && FighterStateMachine.CanAct(sim.Fighter1)) free1 = tick;
                if (free2 < 0 && FighterStateMachine.CanAct(sim.Fighter2)) free2 = tick;
            }
            Assert.AreEqual(blocked ? move.AdvantageOnBlock : move.AdvantageOnHit, free2 - free1);
        }

        [Test]
        public void OneAttackHitsOnlyOnceAndHoldingTheButtonDoesNotRepeat()
        {
            for (int i = 0; i < 80; i++) sim.Step(InputButtons.LeftKick, None);
            Assert.AreEqual(1, sim.Fighter2.HitCount);
        }

        [Test]
        public void EqualAttacksHitEachOther()
        {
            sim.Step(InputButtons.LeftPunch, InputButtons.LeftPunch);
            for (int i = 0; i < 15; i++) sim.Step(None, None);
            Assert.AreEqual(1, sim.Fighter1.HitCount);
            Assert.AreEqual(1, sim.Fighter2.HitCount);
        }

        [Test]
        public void BeingHitStopsAnAttack()
        {
            sim.Step(InputButtons.LeftPunch, InputButtons.RightKick);
            for (int i = 0; i < 40; i++) sim.Step(None, None);
            Assert.AreEqual(1, sim.Fighter2.HitCount);
            Assert.AreEqual(0, sim.Fighter1.HitCount);
        }

        [Test]
        public void AnEarlySidestepAvoidsAKick()
        {
            // Fighter 2 taps Up just as the slow kick starts.
            sim.Step(InputButtons.RightKick, InputButtons.Up);
            for (int i = 0; i < 40; i++) sim.Step(None, None);
            Assert.AreEqual(0, sim.Fighter2.HitCount);
        }

        [Test]
        public void ChipDamageCannotFinishAFighterButAHitCan()
        {
            sim.Fighter2.Health = 1;
            Attack(moves[2], StandBlock);
            Assert.AreEqual(1, sim.Fighter2.Health);

            PlaceApart(10000);
            sim.Fighter2.Health = 1;
            Attack(moves[2], None);
            Assert.AreEqual(0, sim.Fighter2.Health);
            for (int i = 0; i < CombatSimulation.HealthRefillTicks; i++) sim.Step(None, None);
            Assert.AreEqual(180, sim.Fighter2.Health);
        }

        [Test]
        public void AFighterHitInTheAirLandsAndRecovers()
        {
            for (int i = 0; i < 12; i++) sim.Step(None, InputButtons.Up);
            sim.Step(InputButtons.LeftPunch, None);
            bool wasHitInAir = false;
            for (int i = 0; i < 100; i++)
            {
                sim.Step(None, None);
                wasHitInAir |= sim.Fighter2.State == FighterStateId.Hitstun && sim.Fighter2.Y > 0;
            }
            Assert.IsTrue(wasHitInAir);
            Assert.AreEqual(0, sim.Fighter2.Y);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter2.State);
        }
    }
}
