namespace Ryugeki.Combat.States
{
    /// <summary>Circles around the opponent, keeping the same distance.</summary>
    public sealed class SidestepState : FighterStateBehaviour
    {
        public override void Tick(ref FighterSimState fighter, FighterConfig config, int opponentX, int opponentZ)
        {
            MovementSettings settings = config.Movement;
            if (fighter.StateTicks < settings.sidestepTicks)
                Circle(ref fighter, settings.sidestepSpeed * fighter.SidestepDirection, opponentX, opponentZ);

            if (fighter.StateTicks >= settings.sidestepTicks + settings.sidestepRecoveryTicks - 1)
                FighterStateMachine.ChangeState(ref fighter, FighterStateId.Idle);
        }

        private static void Circle(ref FighterSimState fighter, int distance, int opponentX, int opponentZ)
        {
            int fromX = fighter.X - opponentX;
            int fromZ = fighter.Z - opponentZ;
            int radius = FixedMath.Length(fromX, fromZ);

            // At a right angle to the facing direction. The sign makes "background" the same
            // way on screen for both fighters.
            int side = fighter.OpponentIsRight ? distance : -distance;
            fromX += FixedMath.Along(-fighter.FaceZ, side);
            fromZ += FixedMath.Along(fighter.FaceX, side);

            // A straight step ends slightly too far away, so pull back onto the circle.
            int newRadius = FixedMath.Length(fromX, fromZ);
            if (newRadius == 0) return;
            fighter.X = opponentX + FixedMath.DivideRounded((long)fromX * radius, newRadius);
            fighter.Z = opponentZ + FixedMath.DivideRounded((long)fromZ * radius, newRadius);
        }
    }
}
