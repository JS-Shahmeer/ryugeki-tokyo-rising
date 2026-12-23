namespace Ryugeki.Combat.States
{
    /// <summary>Startup on the ground, a fixed arc in the air, then a short landing.</summary>
    public sealed class JumpState : FighterStateBehaviour
    {
        public override void Tick(ref FighterSimState fighter, FighterConfig config, int opponentX, int opponentZ)
        {
            MovementSettings settings = config.Movement;
            if (fighter.LandingTicks > 0)
            {
                fighter.LandingTicks--;
                if (fighter.LandingTicks == 0) FighterStateMachine.ChangeState(ref fighter, FighterStateId.Idle);
                return;
            }

            if (fighter.StateTicks < settings.jumpStartupTicks) return;
            if (fighter.StateTicks == settings.jumpStartupTicks) fighter.VelocityY = settings.jumpVelocity;

            fighter.Y += fighter.VelocityY;
            fighter.VelocityY -= settings.gravity;
            MoveForward(ref fighter, fighter.AirSpeed);
            if (fighter.Y > 0) return;

            fighter.Y = 0;
            fighter.VelocityY = 0;
            fighter.AirSpeed = 0;
            fighter.LandingTicks = settings.landingTicks;
            if (fighter.LandingTicks <= 0) FighterStateMachine.ChangeState(ref fighter, FighterStateId.Idle);
        }
    }
}
