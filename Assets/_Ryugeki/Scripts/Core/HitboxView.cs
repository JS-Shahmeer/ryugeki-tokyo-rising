using Ryugeki.Combat;
using UnityEngine;

namespace Ryugeki.Core
{
    /// <summary>
    /// Development tool: draws the areas the simulation really uses. Green is where a fighter can
    /// be hit. Red is an attack that can hit right now. Toggle it with the BOX button.
    /// </summary>
    public sealed class HitboxView : MonoBehaviour
    {
        private const float MetresPerUnit = 1f / FixedMath.UnitsPerMetre;

        [SerializeField] private CombatTick combatTick;
        [SerializeField] private Transform hurtbox1;
        [SerializeField] private Transform hurtbox2;
        [SerializeField] private Transform hitbox1;
        [SerializeField] private Transform hitbox2;
        [SerializeField] private bool isVisible;

        /// <summary>Called by the BOX button on screen.</summary>
        public void Toggle() => isVisible = !isVisible;

        private void LateUpdate()
        {
            CombatSimulation simulation = combatTick.Simulation;
            Draw(in simulation.Fighter1, simulation.Config1, hurtbox1, hitbox1);
            Draw(in simulation.Fighter2, simulation.Config2, hurtbox2, hitbox2);
        }

        private void Draw(in FighterSimState fighter, FighterConfig config, Transform hurtbox, Transform hitbox)
        {
            hurtbox.gameObject.SetActive(isVisible);
            AttackMove move = fighter.State == FighterStateId.Attack ? config.Moves[fighter.MoveIndex] : null;

            // StateTicks has already moved on to the next tick, so step back one.
            bool isActive = isVisible && move != null && move.IsActive(fighter.StateTicks - 1);
            hitbox.gameObject.SetActive(isActive);
            if (!isVisible) return;

            // A Unity cylinder is 2 metres tall and 1 metre wide.
            float height = HitboxSystem.HurtHeight(in fighter) * MetresPerUnit;
            float width = HitboxSystem.HurtRadius * 2f * MetresPerUnit;
            hurtbox.position = new Vector3(fighter.X, fighter.Y, fighter.Z) * MetresPerUnit + Vector3.up * (height * 0.5f);
            hurtbox.localScale = new Vector3(width, height * 0.5f, width);

            if (!isActive) return;
            HitboxSystem.GetHitboxCentre(in fighter, move, out int x, out int y, out int z);
            hitbox.position = new Vector3(x, y, z) * MetresPerUnit;
            hitbox.localScale = Vector3.one * (move.hitRadius * 2f * MetresPerUnit);
        }
    }
}
