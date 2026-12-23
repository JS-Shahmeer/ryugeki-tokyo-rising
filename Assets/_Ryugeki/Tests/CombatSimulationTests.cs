using System;
using NUnit.Framework;
using Ryugeki.Combat;
using Ryugeki.Controls;
#if UNITY_5_3_OR_NEWER
using UnityEngine.TestTools.Constraints;
// Unity's "Is" includes everything in NUnit's, plus the memory check used below.
using Is = UnityEngine.TestTools.Constraints.Is;
#endif

namespace Ryugeki.Tests
{
    /// <summary>
    /// Automatic checks for the fight logic, like Jest tests.
    /// Run them in Unity with Window > General > Test Runner > EditMode > Run All.
    /// </summary>
    public class CombatSimulationTests
    {
        private const InputButtons None = InputButtons.None;
        private const InputButtons Left = InputButtons.Left;
        private const InputButtons Right = InputButtons.Right;
        private const InputButtons Up = InputButtons.Up;
        private const InputButtons Down = InputButtons.Down;

        // Every combination of the nine buttons.
        private const int AllButtons = 511;

        private MovementSettings settings;
        private CombatSimulation sim;

        [SetUp]
        public void SetUp()
        {
            settings = new MovementSettings();
            sim = new CombatSimulation(
                new FighterConfig(settings, DefaultMoves.Create(), 180),
                new FighterConfig(new MovementSettings(), DefaultMoves.Create(), 180));
        }

        private void Hold(InputButtons input1, int ticks, InputButtons input2 = None)
        {
            for (int i = 0; i < ticks; i++) sim.Step(input1, input2);
        }

        private int Distance() =>
            FixedMath.Length(sim.Fighter2.X - sim.Fighter1.X, sim.Fighter2.Z - sim.Fighter1.Z);

        [Test]
        public void WalkingStartsOnTheSameTickAndStopsOnRelease()
        {
            int start = sim.Fighter1.X;
            Hold(Right, 1);
            Assert.AreEqual(FighterStateId.WalkForward, sim.Fighter1.State);
            Assert.AreEqual(start + settings.walkForwardSpeed, sim.Fighter1.X);
            Hold(None, 1);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
        }

        [Test]
        public void ForwardAndBackDependOnTheSide()
        {
            Hold(Left, 1, Left);
            Assert.AreEqual(FighterStateId.WalkBack, sim.Fighter1.State);
            Assert.AreEqual(FighterStateId.WalkForward, sim.Fighter2.State);
        }

        [Test]
        public void OppositeDirectionsCancelOut()
        {
            Hold(Left | Right, 5);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
            Hold(Up | Down, 20);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
        }

        [Test]
        public void HoldingDownCrouchesAtOnceAndALongHoldDoesNotSidestep()
        {
            Hold(Down, 1);
            Assert.AreEqual(FighterStateId.Crouch, sim.Fighter1.State);
            Hold(Down, 30);
            Hold(None, 1);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
        }

        [TestCase(InputButtons.Up, 1)]
        [TestCase(InputButtons.Down, -1)]
        public void TappingUpOrDownSidestepsBothFightersTheSameWayOnScreen(InputButtons button, int side)
        {
            int distance = Distance();
            Hold(button, 3);
            Hold(None, 1);
            Assert.AreEqual(FighterStateId.Sidestep, sim.Fighter1.State);
            Hold(None, settings.sidestepTicks + settings.sidestepRecoveryTicks - 1);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
            Assert.Greater(sim.Fighter1.Z * side, 5000);
            Assert.That(Distance(), Is.EqualTo(distance).Within(20), "A sidestep should keep its distance.");

            sim.Reset();
            Hold(None, 3, button);
            Hold(None, settings.sidestepTicks + settings.sidestepRecoveryTicks);
            Assert.Greater(sim.Fighter2.Z * side, 5000);
        }

        [Test]
        public void HoldingUpJumpsOnceAndLands()
        {
            int highest = 0, jumps = 0;
            FighterStateId last = FighterStateId.Idle;
            for (int i = 0; i < 200; i++)
            {
                sim.Step(Up, None);
                highest = Math.Max(highest, sim.Fighter1.Y);
                if (sim.Fighter1.State == FighterStateId.Jump && last != FighterStateId.Jump) jumps++;
                last = sim.Fighter1.State;
            }
            Assert.AreEqual(1, jumps);
            Assert.That(highest, Is.InRange(8000, 13000));
            Assert.AreEqual(0, sim.Fighter1.Y);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
        }

        [Test]
        public void DiagonalJumpStartsAtOnceAndMovesForward()
        {
            int start = sim.Fighter1.X;
            Hold(Left, 60); // Make room first.
            int from = sim.Fighter1.X;
            Assert.Less(from, start);
            Hold(None, 1);
            Hold(Up | Right, 1);
            Assert.AreEqual(FighterStateId.Jump, sim.Fighter1.State);
            Hold(None, 60);
            Assert.Greater(sim.Fighter1.X, from + 10000);
        }

        [Test]
        public void DoubleTapDashesButTwoSlowTapsDoNot()
        {
            Hold(Right, 2);
            Hold(None, 3);
            Hold(Right, 1);
            Assert.AreEqual(FighterStateId.Dash, sim.Fighter1.State);

            sim.Reset();
            Hold(Right, 2);
            Hold(None, CommandParser.DoubleTapTicks);
            Hold(Right, 1);
            Assert.AreEqual(FighterStateId.WalkForward, sim.Fighter1.State);
        }

        [Test]
        public void DashButtonDashesForwardOrBack()
        {
            Hold(InputButtons.Dash, 1);
            Assert.AreEqual(FighterStateId.Dash, sim.Fighter1.State);
            sim.Reset();
            Hold(InputButtons.Dash | Left, 1);
            Assert.AreEqual(FighterStateId.Backdash, sim.Fighter1.State);
            Hold(None, settings.backdashTicks + settings.backdashRecoveryTicks - 1);
            Assert.AreEqual(FighterStateId.Idle, sim.Fighter1.State);
        }

        [Test]
        public void FightersNeverOverlapLeaveTheStageOrLoseFacing()
        {
            var random = new Random(12345);
            InputButtons input1 = None, input2 = None;
            for (int i = 0; i < 200000; i++)
            {
                if (random.Next(6) == 0) input1 = (InputButtons)random.Next(AllButtons + 1);
                if (random.Next(6) == 0) input2 = (InputButtons)random.Next(AllButtons + 1);
                sim.Step(input1, input2);

                Assert.GreaterOrEqual(Distance(), CombatSimulation.MinDistance - 10);
                CheckFighter(sim.Fighter1);
                CheckFighter(sim.Fighter2);
            }
        }

        private static void CheckFighter(in FighterSimState fighter)
        {
            Assert.LessOrEqual(Math.Abs(fighter.X), CombatSimulation.StageHalfSize);
            Assert.LessOrEqual(Math.Abs(fighter.Z), CombatSimulation.StageHalfSize);
            Assert.GreaterOrEqual(fighter.Y, 0);
            Assert.That(fighter.Health, Is.InRange(0, 180));
            Assert.That(FixedMath.Length(fighter.FaceX, fighter.FaceZ),
                Is.EqualTo(FixedMath.DirectionOne).Within(3));
        }

        [Test]
        public void RestoringASavedStateReplaysExactly()
        {
            var random = new Random(777);
            var inputs = new InputButtons[2000];
            for (int i = 0; i < inputs.Length; i++) inputs[i] = (InputButtons)random.Next(AllButtons + 1);

            for (int i = 0; i < 500; i++) sim.Step(inputs[i], inputs[inputs.Length - 1 - i]);
            FighterSimState saved1 = sim.Fighter1, saved2 = sim.Fighter2;

            for (int i = 500; i < 1500; i++) sim.Step(inputs[i], inputs[inputs.Length - 1 - i]);
            FighterSimState expected1 = sim.Fighter1, expected2 = sim.Fighter2;

            sim.Fighter1 = saved1;
            sim.Fighter2 = saved2;
            for (int i = 500; i < 1500; i++) sim.Step(inputs[i], inputs[inputs.Length - 1 - i]);

            // Struct Equals compares every field.
            Assert.IsTrue(expected1.Equals(sim.Fighter1));
            Assert.IsTrue(expected2.Equals(sim.Fighter2));
        }

        [Test]
        public void BothFightersAreTreatedEqually()
        {
            // Mirrored inputs must give mirrored positions.
            var random = new Random(99);
            for (int i = 0; i < 5000; i++)
            {
                var input = (InputButtons)random.Next(AllButtons + 1);
                InputButtons mirrored = input & ~(Left | Right);
                if ((input & Left) != 0) mirrored |= Right;
                if ((input & Right) != 0) mirrored |= Left;
                sim.Step(input, mirrored);
                Assert.AreEqual(sim.Fighter1.State, sim.Fighter2.State);
                Assert.AreEqual(-sim.Fighter1.X, sim.Fighter2.X);
                Assert.AreEqual(sim.Fighter1.Z, sim.Fighter2.Z);
            }
        }

        [Test]
        public void SteppingCreatesNoGarbage()
        {
            Hold(Right | Up, 200);
#if UNITY_5_3_OR_NEWER
            Assert.That(() => StepMany(), Is.Not.AllocatingGCMemory());
#else
            long before = GC.GetAllocatedBytesForCurrentThread();
            StepMany();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.AreEqual(0, allocated);
#endif
        }

        private void StepMany()
        {
            for (int i = 0; i < 10000; i++) sim.Step((InputButtons)(i / 7 % 512), (InputButtons)(i / 5 % 512));
        }
    }
}
