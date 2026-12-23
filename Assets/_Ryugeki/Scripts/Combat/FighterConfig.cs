namespace Ryugeki.Combat
{
    /// <summary>Everything the simulation needs to know about a fighter. It never changes in a fight.</summary>
    public sealed class FighterConfig
    {
        public readonly MovementSettings Movement;
        public readonly AttackMove[] Moves;
        public readonly int MaxHealth;

        public FighterConfig(MovementSettings movement, AttackMove[] moves, int maxHealth)
        {
            Movement = movement;
            Moves = moves;
            MaxHealth = maxHealth;
        }

        /// <summary>Finds the move for the pressed buttons, or -1 if there is none.</summary>
        public int FindMove(Controls.InputButtons pressed, bool down)
        {
            for (int i = 0; i < Moves.Length; i++)
                if (Moves[i].needsDown == down && (Moves[i].button & pressed) != 0) return i;
            return -1;
        }
    }
}
