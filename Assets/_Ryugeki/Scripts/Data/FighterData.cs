using Ryugeki.Combat;
using UnityEngine;

namespace Ryugeki.Data
{
    /// <summary>
    /// The settings for one fighter. A ScriptableObject is a data file that lives in the project,
    /// like a JSON config you edit in the Inspector. Create one with
    /// right-click > Create > Ryugeki > Fighter Data.
    /// </summary>
    [CreateAssetMenu(menuName = "Ryugeki/Fighter Data", fileName = "FighterData")]
    public sealed class FighterData : ScriptableObject
    {
        [SerializeField] private string displayName = "Fighter";
        [SerializeField, Min(1)] private int maxHealth = 180;
        [SerializeField] private MovementSettings movement = new MovementSettings();
        [SerializeField] private MoveData[] moves = System.Array.Empty<MoveData>();

        public string DisplayName => displayName;

        /// <summary>Collects everything the simulation needs. Called once when a fight starts.</summary>
        public FighterConfig CreateConfig()
        {
            var attackMoves = new AttackMove[moves.Length];
            for (int i = 0; i < moves.Length; i++) attackMoves[i] = moves[i].Move;
            return new FighterConfig(movement, attackMoves, maxHealth);
        }
    }
}
