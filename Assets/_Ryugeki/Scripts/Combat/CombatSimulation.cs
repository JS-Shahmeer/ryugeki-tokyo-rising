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

        /// <summary>Until rounds exist (Phase 5), health refills after this long without a hit.</summary>
        public const int HealthRefillTicks = 150;

        private const int StartDistanceFromCentre = 12500;

        private readonly FighterConfig config1;
        private readonly FighterConfig config2;

        // Public fields, so callers can read them by reference without copying.
        public FighterSimState Fighter1;
        public FighterSimState Fighter2;

        public int TickCount { get; private set; }
        public FighterConfig Config1 => config1;
        public FighterConfig Config2 => config2;

        public CombatSimulation(FighterConfig config1, FighterConfig config2)
        {
            this.config1 = config1;
            this.config2 = config2;
            Reset();
        }

        public void Reset()
        {
            TickCount = 0;
            Fighter1 = new FighterSimState
            {
                X = -StartDistanceFromCentre, FaceX = FixedMath.DirectionOne, OpponentIsRight = true,
                Health = config1.MaxHealth
            };
            Fighter2 = new FighterSimState
            {
                X = StartDistanceFromCentre, FaceX = -FixedMath.DirectionOne, OpponentIsRight = false,
                Health = config2.MaxHealth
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
            FighterStateMachine.Tick(ref Fighter1, config1, in command1, x2, z2);
            FighterStateMachine.Tick(ref Fighter2, config2, in command2, x1, z1);

            KeepOnStage(ref Fighter1);
            KeepOnStage(ref Fighter2);
            KeepApart();
            FaceEachOther();

            // Check both attacks before applying either, so two attacks can hit each other.
            HitResult on2 = HitboxSystem.Check(in Fighter1, config1, in Fighter2, in command2);
            HitResult on1 = HitboxSystem.Check(in Fighter2, config2, in Fighter1, in command1);
            HitboxSystem.Apply(on2, ref Fighter1, config1, ref Fighter2, in command2);
            HitboxSystem.Apply(on1, ref Fighter2, config2, ref Fighter1, in command1);

            RefillHealth(ref Fighter1, config1);
            RefillHealth(ref Fighter2, config2);
            TickCount++;
        }

        private static void RefillHealth(ref FighterSimState fighter, FighterConfig config)
        {
            if (fighter.Health >= config.MaxHealth) return;
            fighter.TicksSinceHit++;
            if (fighter.TicksSinceHit >= HealthRefillTicks) fighter.Health = config.MaxHealth;
        }

        private static void KeepOnStage(ref FighterSimState fighter)
        {
            fighter.X = FixedMath.Clamp(fighter.X, -StageHalfSize, StageHalfSize);
            fighter.Z = FixedMath.Clamp(fighter.Z, -StageHalfSize, StageHalfSize);
        }

        private int Distance() => FixedMath.Length(Fighter2.X - Fighter1.X, Fighter2.Z - Fighter1.Z);

        /// <summary>Stops the fighters overlapping. It ignores height, so nobody can jump over.</summary>
        private void KeepApart()
        {
            int distance = Distance();
            int overlap = MinDistance - distance;
            if (overlap <= 0) return;

            // The direction from fighter 1 to 2. On the same spot there is none, so use the facing.
            int directionX = Fighter1.FaceX, directionZ = Fighter1.FaceZ;
            if (distance > 0)
            {
                directionX = FixedMath.DivideRounded((long)(Fighter2.X - Fighter1.X) * FixedMath.DirectionOne, distance);
                directionZ = FixedMath.DivideRounded((long)(Fighter2.Z - Fighter1.Z) * FixedMath.DirectionOne, distance);
            }

            int half = (overlap + 1) / 2;
            Push(ref Fighter1, directionX, directionZ, -half);
            Push(ref Fighter2, directionX, directionZ, half);

            // If a wall stopped one fighter, the other takes the rest of the push.
            overlap = MinDistance - Distance();
            if (overlap <= 0) return;
            Push(ref Fighter2, directionX, directionZ, overlap);

            overlap = MinDistance - Distance();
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

            int faceX = FixedMath.DivideRounded((long)x * FixedMath.DirectionOne, length);
            int faceZ = FixedMath.DivideRounded((long)z * FixedMath.DirectionOne, length);

            // An attack keeps the direction it started with, so a well-timed sidestep avoids it.
            if (Fighter1.State != FighterStateId.Attack)
            {
                Fighter1.FaceX = faceX;
                Fighter1.FaceZ = faceZ;
            }
            if (Fighter2.State != FighterStateId.Attack)
            {
                Fighter2.FaceX = -faceX;
                Fighter2.FaceZ = -faceZ;
            }
        }
    }
}
