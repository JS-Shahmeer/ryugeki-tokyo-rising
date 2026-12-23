namespace Ryugeki.Combat.States
{
    /// <summary>A quick burst forward (1) or back (-1), then a short recovery with no control.</summary>
    public sealed class DashState : FighterStateBehaviour
    {
        private readonly int direction;
        public DashState(int direction) => this.direction = direction;

        public override void Tick(ref FighterSimState fighter, FighterConfig config, int opponentX, int opponentZ)
        {
            MovementSettings settings = config.Movement;
            bool forward = direction > 0;
            int moveTicks = forward ? settings.dashTicks : settings.backdashTicks;
            int totalTicks = moveTicks + (forward ? settings.dashRecoveryTicks : settings.backdashRecoveryTicks);

            if (fighter.StateTicks < moveTicks)
                MoveForward(ref fighter, forward ? settings.dashSpeed : -settings.backdashSpeed);

            if (fighter.StateTicks >= totalTicks - 1)
                FighterStateMachine.ChangeState(ref fighter, FighterStateId.Idle);
        }
    }
}
