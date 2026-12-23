using Ryugeki.Combat.States;
using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>
    /// Runs the current state and handles changes between states. Each state has one shared
    /// object that stores nothing itself, so changing state creates no garbage.
    /// </summary>
    public static class FighterStateMachine
    {
        // The order must match FighterStateId.
        private static readonly FighterStateBehaviour[] States =
        {
            new IdleState(),
            new WalkState(1),
            new WalkState(-1),
            new CrouchState(),
            new JumpState(),
            new SidestepState(),
            new DashState(1),
            new DashState(-1)
        };

        public static void Tick(ref FighterSimState fighter, MovementSettings settings,
            in FighterCommand command, int opponentX, int opponentZ)
        {
            // Free states react to new input on the same tick, so controls feel immediate.
            if (States[(int)fighter.State].CanAct) ChooseState(ref fighter, settings, in command);

            FighterStateId before = fighter.State;
            States[(int)before].Tick(ref fighter, settings, opponentX, opponentZ);
            if (fighter.State == before) fighter.StateTicks++;
        }

        /// <summary>Picks the next state from the player's command. The order sets the priority.</summary>
        private static void ChooseState(ref FighterSimState fighter, MovementSettings settings,
            in FighterCommand command)
        {
            if (command.Jump)
            {
                fighter.Commands.UpUsed = true;
                fighter.AirSpeed = command.Move > 0 ? settings.jumpForwardSpeed
                    : command.Move < 0 ? -settings.jumpBackSpeed
                    : 0;
                ChangeState(ref fighter, FighterStateId.Jump);
            }
            else if (command.Sidestep != 0)
            {
                fighter.SidestepDirection = command.Sidestep;
                ChangeState(ref fighter, FighterStateId.Sidestep);
            }
            else if (command.DashBack) ChangeState(ref fighter, FighterStateId.Backdash);
            else if (command.DashForward) ChangeState(ref fighter, FighterStateId.Dash);
            else if (command.Crouch) KeepOrChange(ref fighter, FighterStateId.Crouch);
            else if (command.Move > 0) KeepOrChange(ref fighter, FighterStateId.WalkForward);
            else if (command.Move < 0) KeepOrChange(ref fighter, FighterStateId.WalkBack);
            else KeepOrChange(ref fighter, FighterStateId.Idle);
        }

        public static void ChangeState(ref FighterSimState fighter, FighterStateId next)
        {
            fighter.State = next;
            fighter.StateTicks = 0;
        }

        private static void KeepOrChange(ref FighterSimState fighter, FighterStateId next)
        {
            if (fighter.State != next) ChangeState(ref fighter, next);
        }
    }
}
