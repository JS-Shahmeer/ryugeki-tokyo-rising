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
            new DashState(-1),
            new AttackState(),
            new StunState(),
            new StunState()
        };

        /// <summary>True if the fighter is free to start a new action.</summary>
        public static bool CanAct(in FighterSimState fighter) => States[(int)fighter.State].CanAct;

        public static void Tick(ref FighterSimState fighter, FighterConfig config,
            in FighterCommand command, int opponentX, int opponentZ)
        {
            fighter.HitboxActive = false;

            // Free states react to new input on the same tick, so controls feel immediate.
            if (CanAct(in fighter)) ChooseState(ref fighter, config, in command);

            FighterStateId before = fighter.State;
            States[(int)before].Tick(ref fighter, config, opponentX, opponentZ);
            if (fighter.State == before) fighter.StateTicks++;
        }

        /// <summary>Picks the next state from the player's command. The order sets the priority.</summary>
        private static void ChooseState(ref FighterSimState fighter, FighterConfig config,
            in FighterCommand command)
        {
            if (command.Attack != InputButtons.None && TryAttack(ref fighter, config, in command)) return;

            if (command.Jump)
            {
                fighter.Commands.UpUsed = true;
                fighter.AirSpeed = command.Move > 0 ? config.Movement.jumpForwardSpeed
                    : command.Move < 0 ? -config.Movement.jumpBackSpeed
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

        private static bool TryAttack(ref FighterSimState fighter, FighterConfig config, in FighterCommand command)
        {
            int moveIndex = config.FindMove(command.Attack, command.Crouch);
            if (moveIndex < 0) return false;

            ChangeState(ref fighter, FighterStateId.Attack);
            fighter.MoveIndex = moveIndex;
            fighter.AttackConnected = false;
            fighter.IsLow = config.Moves[moveIndex].staysLow;
            return true;
        }

        public static void ChangeState(ref FighterSimState fighter, FighterStateId next)
        {
            fighter.State = next;
            fighter.StateTicks = 0;
            fighter.IsLow = next == FighterStateId.Crouch;
        }

        private static void KeepOrChange(ref FighterSimState fighter, FighterStateId next)
        {
            if (fighter.State != next) ChangeState(ref fighter, next);
        }
    }
}
