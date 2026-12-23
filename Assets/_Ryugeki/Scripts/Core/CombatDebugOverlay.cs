using System;
using Ryugeki.Combat;
using UnityEngine;

namespace Ryugeki.Core
{
    /// <summary>Development tool: shows what each fighter is doing. Hidden in release builds.</summary>
    public sealed class CombatDebugOverlay : MonoBehaviour
    {
        // Looked up once, because converting an enum to text allocates memory.
        private static readonly string[] StateNames = Enum.GetNames(typeof(FighterStateId));

        [SerializeField] private CombatTick combatTick;

        private GUIStyle style;

        private void Awake()
        {
            if (!Debug.isDebugBuild) enabled = false;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;

            style ??= new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter
            };
            style.fontSize = Mathf.Max(16, Screen.height / 24);

            float width = Screen.width * 0.25f;
            float height = style.fontSize * 2f;
            float top = Screen.height * 0.12f;
            CombatSimulation simulation = combatTick.Simulation;
            GUI.Label(new Rect(Screen.width * 0.25f, top, width, height), StateNames[(int)simulation.Fighter1.State], style);
            GUI.Label(new Rect(Screen.width * 0.5f, top, width, height), StateNames[(int)simulation.Fighter2.State], style);
        }
    }
}
