namespace Ryugeki.Controls
{
    /// <summary>
    /// What the parser remembers between ticks. It is part of the fight state, so that a saved
    /// fight can be restored exactly.
    /// A struct is copied by value, unlike a class or a JavaScript object, and creates no garbage.
    /// </summary>
    public struct CommandState
    {
        public InputButtons Held;
        public int UpTicks;
        public int DownTicks;
        public int ForwardTapWindow;
        public int BackTapWindow;

        /// <summary>True once a hold of Up has produced a jump, so one press gives one jump.</summary>
        public bool UpUsed;
    }

    /// <summary>What the player wants to do this tick, relative to the opponent.</summary>
    public struct FighterCommand
    {
        /// <summary>1 = forward, -1 = back, 0 = neither.</summary>
        public int Move;
        public bool Crouch;
        public bool Jump;
        public bool DashForward;
        public bool DashBack;

        /// <summary>1 = into the background, -1 = towards the camera, 0 = none.</summary>
        public int Sidestep;

        /// <summary>Attack buttons pressed this tick. Holding a button attacks only once.</summary>
        public InputButtons Attack;
    }

    /// <summary>Turns raw buttons into fighting commands: taps, holds and double taps.</summary>
    public static class CommandParser
    {
        /// <summary>Up or Down released within this many ticks is a tap (a sidestep).</summary>
        public const int TapTicks = 7;

        /// <summary>The second tap of a dash must come within this many ticks.</summary>
        public const int DoubleTapTicks = 14;

        public static FighterCommand Parse(ref CommandState state, InputButtons raw, bool opponentIsRight)
        {
            InputButtons held = RemoveOpposites(raw);
            InputButtons pressed = held & ~state.Held;
            state.Held = held;

            InputButtons forwardButton = opponentIsRight ? InputButtons.Right : InputButtons.Left;
            InputButtons backButton = opponentIsRight ? InputButtons.Left : InputButtons.Right;

            var command = new FighterCommand { Attack = pressed & InputButtons.AnyAttack };
            if ((held & forwardButton) != 0) command.Move = 1;
            else if ((held & backButton) != 0) command.Move = -1;

            ParseDash(ref state, ref command, pressed, forwardButton, backButton);
            ParseVertical(ref state, ref command, held);
            return command;
        }

        private static void ParseDash(ref CommandState state, ref FighterCommand command,
            InputButtons pressed, InputButtons forwardButton, InputButtons backButton)
        {
            if (state.ForwardTapWindow > 0) state.ForwardTapWindow--;
            if (state.BackTapWindow > 0) state.BackTapWindow--;

            if ((pressed & forwardButton) != 0)
            {
                command.DashForward = state.ForwardTapWindow > 0;
                state.ForwardTapWindow = command.DashForward ? 0 : DoubleTapTicks;
                state.BackTapWindow = 0;
            }
            else if ((pressed & backButton) != 0)
            {
                command.DashBack = state.BackTapWindow > 0;
                state.BackTapWindow = command.DashBack ? 0 : DoubleTapTicks;
                state.ForwardTapWindow = 0;
            }

            if ((pressed & InputButtons.Dash) != 0)
            {
                command.DashBack = command.Move < 0;
                command.DashForward = !command.DashBack;
            }
        }

        private static void ParseVertical(ref CommandState state, ref FighterCommand command, InputButtons held)
        {
            if ((held & InputButtons.Up) != 0)
            {
                state.UpTicks++;
                // A diagonal can't be a sidestep, so it jumps at once. Straight up has to wait
                // until it is clearly a hold and not a tap.
                command.Jump = !state.UpUsed && (command.Move != 0 || state.UpTicks > TapTicks);
            }
            else
            {
                if (state.UpTicks > 0 && state.UpTicks <= TapTicks && !state.UpUsed) command.Sidestep = 1;
                state.UpTicks = 0;
                state.UpUsed = false;
            }

            if ((held & InputButtons.Down) != 0)
            {
                // Crouching starts at once, because ducking must never feel late.
                state.DownTicks++;
                command.Crouch = true;
            }
            else
            {
                if (state.DownTicks > 0 && state.DownTicks <= TapTicks && command.Move == 0) command.Sidestep = -1;
                state.DownTicks = 0;
            }
        }

        /// <summary>Left + Right cancel out, and so do Up + Down.</summary>
        private static InputButtons RemoveOpposites(InputButtons buttons)
        {
            const InputButtons horizontal = InputButtons.Left | InputButtons.Right;
            const InputButtons vertical = InputButtons.Up | InputButtons.Down;
            if ((buttons & horizontal) == horizontal) buttons &= ~horizontal;
            if ((buttons & vertical) == vertical) buttons &= ~vertical;
            return buttons;
        }
    }
}
