using Ryugeki.Combat;
using UnityEngine;

namespace Ryugeki.Core
{
    /// <summary>
    /// The heartbeat of the fight. Phones draw at uneven speeds, so this collects real time and
    /// runs the simulation in exact steps of 1/60 second: sometimes none in a frame, sometimes two.
    /// </summary>
    public sealed class CombatTick : MonoBehaviour
    {
        public const int TicksPerSecond = 60;
        private const float SecondsPerTick = 1f / TicksPerSecond;

        // After a long freeze, slow down instead of trying to catch up all at once.
        private const int MaxTicksPerFrame = 5;

        [SerializeField] private FighterController fighter1;
        [SerializeField] private FighterController fighter2;

        private CombatSimulation simulation;
        private FighterSimState previous1;
        private FighterSimState previous2;
        private float unusedTime;

        /// <summary>For display and debugging only. Don't change it from outside.</summary>
        public CombatSimulation Simulation => simulation;

        private void Awake()
        {
            simulation = new CombatSimulation(fighter1.Data.CreateConfig(), fighter2.Data.CreateConfig());
            previous1 = simulation.Fighter1;
            previous2 = simulation.Fighter2;
        }

        private void Update()
        {
            unusedTime += Mathf.Min(Time.unscaledDeltaTime, MaxTicksPerFrame * SecondsPerTick);

            while (unusedTime >= SecondsPerTick)
            {
                unusedTime -= SecondsPerTick;
                previous1 = simulation.Fighter1;
                previous2 = simulation.Fighter2;
                simulation.Step(fighter1.ReadInput(), fighter2.ReadInput());
            }

            float blend = unusedTime * TicksPerSecond;
            fighter1.Render(in previous1, in simulation.Fighter1, simulation.Config1, blend);
            fighter2.Render(in previous2, in simulation.Fighter2, simulation.Config2, blend);
        }
    }
}
