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
        [SerializeField] private MovementSettings movement = new MovementSettings();

        public string DisplayName => displayName;
        public MovementSettings Movement => movement;
    }
}
