using Ryugeki.Combat;
using Ryugeki.Core;
using UnityEngine;

namespace Ryugeki.Controls
{
    /// <summary>
    /// Controls player 2 as a practice dummy. It only presses virtual buttons, like a player
    /// would. The keyboard still works for player 2 at the same time.
    /// </summary>
    public sealed class TrainingDummyInput : InputSourceBehaviour
    {
        public enum DummyMode
        {
            Stand,
            StandBlock,
            CrouchBlock,
            Punch
        }

        private const int TicksBetweenPunches = 75;

        [SerializeField] private CombatTick combatTick;
        [SerializeField] private InputSourceBehaviour keyboard;
        [SerializeField] private DummyMode mode = DummyMode.Stand;

        private int punchTimer;

        public DummyMode Mode => mode;

        /// <summary>Called by the dummy button on screen.</summary>
        public void NextMode()
        {
            mode = mode == DummyMode.Punch ? DummyMode.Stand : mode + 1;
            punchTimer = 0;
        }

        public override InputButtons ReadTick() => keyboard.ReadTick() | ChooseButtons();

        private InputButtons ChooseButtons()
        {
            CombatSimulation simulation = combatTick.Simulation;
            InputButtons back = simulation.Fighter2.OpponentIsRight ? InputButtons.Left : InputButtons.Right;
            switch (mode)
            {
                case DummyMode.StandBlock:
                    // Holding back all the time would walk the dummy to the wall.
                    return AttackIsAboutToHit(simulation) ? back : InputButtons.None;

                case DummyMode.CrouchBlock:
                    return back | InputButtons.Down;

                case DummyMode.Punch:
                    punchTimer = (punchTimer + 1) % TicksBetweenPunches;
                    return punchTimer == 0 ? InputButtons.LeftPunch : InputButtons.None;

                default:
                    return InputButtons.None;
            }
        }

        private static bool AttackIsAboutToHit(CombatSimulation simulation)
        {
            ref FighterSimState attacker = ref simulation.Fighter1;
            if (attacker.State != FighterStateId.Attack || attacker.AttackConnected) return false;
            AttackMove move = simulation.Config1.Moves[attacker.MoveIndex];
            return attacker.StateTicks >= move.startup - 3 && attacker.StateTicks < move.startup - 1 + move.active;
        }
    }
}
