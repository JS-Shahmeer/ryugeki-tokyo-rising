using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>
    /// The whole fight as pure logic, with no Unity objects. The same inputs always give the
    /// same result. One call to Step is one tick, which is 1/60 of a second.
    /// </summary>
    public sealed class CombatSimulation
    {
        /// <summary>Half the width of the square stage: 5.5 metres from the centre to each wall.</summary>
        public const int StageHalfSize = 55000;

        /// <summary>The closest the two fighters can get, centre to centre: 0.7 metres.</summary>
        public const int MinDistance = 7000;

        private const int StartDistanceFromCentre = 12500;

        private readonly MovementSettings settings1;
        private readonly MovementSettings settings2;

        // Public fields, so callers can read them by reference without copying.
        public FighterSimState Fighter1;
        public FighterSimState Fighter2;

        public int TickCount { get; private set; }

        public CombatSimulation(MovementSettings settings1, MovementSettings settings2)
        {
            this.settings1 = settings1;
            this.settings2 = settings2;
            Reset();
        }

        public void Reset()
        {
            TickCount = 0;
            Fighter1 = new FighterSimState
            {
                X = -StartDistanceFromCentre, FaceX = FixedMath.DirectionOne, OpponentIsRight = true
            };
            Fighter2 = new FighterSimState
            {
                X = StartDistanceFromCentre, FaceX = -FixedMath.DirectionOne, OpponentIsRight = false
            };
        }

        public void Step(InputButtons input1, InputButtons input2)
        {
            FighterCommand command1 = CommandParser.Parse(ref Fighter1.Commands, input1, Fighter1.OpponentIsRight);
            FighterCommand command2 = CommandParser.Parse(ref Fighter2.Commands, input2, Fighter2.OpponentIsRight);

            // Both fighters react to where the other one was, so neither gets an advantage
            // from being updated first.
            int x1 = Fighter1.X, z1 = Fighter1.Z;
            int x2 = Fighter2.X, z2 = Fighter2.Z;
            FighterStateMachine.Tick(ref Fighter1, settings1, in command1, x2, z2);
            FighterStateMachine.Tick(ref Fighter2, settings2, in command2, x1, z1);

            KeepOnStage(ref Fighter1);
            KeepOnStage(ref Fighter2);
            KeepApart();
            FaceEachOther();
            TickCount++;
        }

        private static void KeepOnStage(ref FighterSimState fighter)
        {
            fighter.X = FixedMath.Clamp(fighter.X, -StageHalfSize, StageHalfSize);
            fighter.Z = FixedMath.Clamp(fighter.Z, -StageHalfSize, StageHalfSize);
        }

        /// <summary>Stops the fighters overlapping. It ignores height, so nobody can jump over.</summary>
        private void KeepApart()
        {
            int overlap = MinDistance - FixedMath.Length(Fighter2.X - Fighter1.X, Fighter2.Z - Fighter1.Z);
            if (overlap <= 0) return;

            // Uses last tick's facing, which still works if both stand on the same spot.
            int directionX = Fighter1.FaceX, directionZ = Fighter1.FaceZ;
            int half = (overlap + 1) / 2;
            Push(ref Fighter1, directionX, directionZ, -half);
            Push(ref Fighter2, directionX, directionZ, half);

            // If a wall stopped one fighter, the other takes the rest of the push.
            overlap = MinDistance - FixedMath.Length(Fighter2.X - Fighter1.X, Fighter2.Z - Fighter1.Z);
            if (overlap <= 0) return;
            Push(ref Fighter2, directionX, directionZ, overlap);

            overlap = MinDistance - FixedMath.Length(Fighter2.X - Fighter1.X, Fighter2.Z - Fighter1.Z);
            if (overlap > 0) Push(ref Fighter1, directionX, directionZ, -overlap);
        }

        private static void Push(ref FighterSimState fighter, int directionX, int directionZ, int distance)
        {
            fighter.X += FixedMath.Along(directionX, distance);
            fighter.Z += FixedMath.Along(directionZ, distance);
            KeepOnStage(ref fighter);
        }

        private void FaceEachOther()
        {
            int x = Fighter2.X - Fighter1.X;
            int z = Fighter2.Z - Fighter1.Z;
            int length = FixedMath.Length(x, z);
            if (length == 0) return; // Same spot: keep the old facing.

            Fighter1.FaceX = FixedMath.DivideRounded((long)x * FixedMath.DirectionOne, length);
            Fighter1.FaceZ = FixedMath.DivideRounded((long)z * FixedMath.DirectionOne, length);
            Fighter2.FaceX = -Fighter1.FaceX;
            Fighter2.FaceZ = -Fighter1.FaceZ;
        }
    }
}
