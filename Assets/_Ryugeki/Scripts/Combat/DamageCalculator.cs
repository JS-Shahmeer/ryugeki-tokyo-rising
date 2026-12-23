namespace Ryugeki.Combat
{
    /// <summary>Works out damage. Combo scaling is added in Phase 4.</summary>
    public static class DamageCalculator
    {
        public static int Calculate(AttackMove move, bool blocked, int defenderHealth)
        {
            if (!blocked) return move.damage < defenderHealth ? move.damage : defenderHealth;

            // Chip damage from a blocked attack can't finish a fighter.
            int most = defenderHealth > 1 ? defenderHealth - 1 : 0;
            return move.chipDamage < most ? move.chipDamage : most;
        }
    }
}
