namespace Ryugeki.Combat.States
{
    /// <summary>Plays one attack: startup, active ticks that can hit, then recovery.</summary>
    public sealed class AttackState : FighterStateBehaviour
    {
        public override void Tick(ref FighterSimState fighter, FighterConfig config, int opponentX, int opponentZ)
        {
            AttackMove move = config.Moves[fighter.MoveIndex];
            int startupTicks = move.startup - 1;

            // Splitting the step this way always adds up to exactly stepIn.
            if (fighter.StateTicks < startupTicks)
                MoveForward(ref fighter, move.stepIn * (fighter.StateTicks + 1) / startupTicks
                                         - move.stepIn * fighter.StateTicks / startupTicks);

            fighter.HitboxActive = move.IsActive(fighter.StateTicks) && !fighter.AttackConnected;

            if (fighter.StateTicks >= move.TotalTicks - 1)
                FighterStateMachine.ChangeState(ref fighter, FighterStateId.Idle);
        }
    }
}
