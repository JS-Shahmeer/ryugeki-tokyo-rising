namespace Ryugeki.Combat.States
{
    /// <summary>
    /// Used for both hitstun and blockstun: no control until the stun runs out, while sliding
    /// back. Anyone hit in the air also falls to the floor.
    /// </summary>
    public sealed class StunState : FighterStateBehaviour
    {
        public override void Tick(ref FighterSimState fighter, FighterConfig config, int opponentX, int opponentZ)
        {
            if (fighter.PushTicks > 0)
            {
                fighter.PushTicks--;
                MoveForward(ref fighter, -fighter.PushSpeed);
            }

            if (fighter.Y > 0)
            {
                fighter.VelocityY -= config.Movement.gravity;
                fighter.Y += fighter.VelocityY;
                if (fighter.Y <= 0)
                {
                    fighter.Y = 0;
                    fighter.VelocityY = 0;
                }
            }

            if (fighter.StunTicks > 0) fighter.StunTicks--;
            if (fighter.StunTicks == 0 && fighter.Y == 0)
                FighterStateMachine.ChangeState(ref fighter, FighterStateId.Idle);
        }
    }
}
