using Ryugeki.Combat;
using UnityEngine;

namespace Ryugeki.Data
{
    /// <summary>
    /// One attack as a data file. Select it in the Project panel and change its numbers in the
    /// Inspector to tune the game without touching code. Animation, sound and effects are added
    /// here in later phases.
    /// </summary>
    [CreateAssetMenu(menuName = "Ryugeki/Move Data", fileName = "MoveData")]
    public sealed class MoveData : ScriptableObject
    {
        [SerializeField] private string displayName = "Move";
        [SerializeField] private AttackMove move = new AttackMove();

        public string DisplayName => displayName;
        public AttackMove Move => move;

        // Unity calls this after every change in the Inspector. It keeps the values usable.
        private void OnValidate()
        {
            move.startup = Mathf.Max(2, move.startup);
            move.active = Mathf.Max(1, move.active);
            move.recovery = Mathf.Max(1, move.recovery);
            move.hitstun = Mathf.Max(1, move.hitstun);
            move.blockstun = Mathf.Max(1, move.blockstun);
            move.damage = Mathf.Max(0, move.damage);
            move.chipDamage = Mathf.Max(0, move.chipDamage);
        }
    }
}
