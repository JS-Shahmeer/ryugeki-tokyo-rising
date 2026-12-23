using System;
using Ryugeki.Combat;
using Ryugeki.Controls;
using UnityEngine;

namespace Ryugeki.Core
{
    /// <summary>
    /// Development tool: shows health, state and the last hit for each fighter. Hidden in release
    /// builds. Phase 5 adds the real health bars.
    /// </summary>
    public sealed class CombatDebugOverlay : MonoBehaviour
    {
        // Looked up once, because converting an enum to text allocates memory.
        private static readonly string[] StateNames = Enum.GetNames(typeof(FighterStateId));
        private static readonly string[] ModeNames = 
        {
            "Dummy: stand", "Dummy: block standing", "Dummy: block crouching", "Dummy: punch"
        };

        [SerializeField] private CombatTick combatTick;
        [SerializeField] private TrainingDummyInput dummy;

        private GUIStyle style;
        private Label label1;
        private Label label2;

        /// <summary>Remembers what was shown, so the text is only rebuilt when something changes.</summary>
        private struct Label
        {
            public string Text;
            private int health;
            private int hitCount;
            private FighterStateId state;

            public void Refresh(in FighterSimState fighter)
            {
                if (Text != null && health == fighter.Health && hitCount == fighter.HitCount && state == fighter.State) return;
                health = fighter.Health;
                hitCount = fighter.HitCount;
                state = fighter.State;

                Text = $"HP {health}\n{StateNames[(int)state]}";
                if (fighter.LastResult == HitResult.None) return;
                Text += fighter.LastResult == HitResult.Blocked ? $"\nBlocked  -{fighter.LastDamage}" : $"\nHit  -{fighter.LastDamage}";
            }
        }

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
            style.fontSize = Mathf.Max(16, Screen.height / 26);

            CombatSimulation simulation = combatTick.Simulation;
            label1.Refresh(in simulation.Fighter1);
            label2.Refresh(in simulation.Fighter2);

            float width = Screen.width * 0.25f;
            float top = Screen.height * 0.1f;
            float height = style.fontSize * 5f;
            GUI.Label(new Rect(Screen.width * 0.25f, top, width, height), label1.Text, style);
            GUI.Label(new Rect(Screen.width * 0.5f, top, width, height), label2.Text, style);
            GUI.Label(new Rect(Screen.width * 0.375f, Screen.height * 0.02f, width, height), ModeNames[(int)dummy.Mode], style);
        }
    }
}
