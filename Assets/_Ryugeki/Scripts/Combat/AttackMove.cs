using System;
using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>Where an attack hits, which decides how it can be blocked.</summary>
    public enum HitLevel : byte
    {
        /// <summary>Block standing. Misses anyone crouching.</summary>
        High,

        /// <summary>Block standing. Hits anyone crouching, even if they block.</summary>
        Mid,

        /// <summary>Block crouching.</summary>
        Low
    }

    /// <summary>
    /// The frame data for one attack. Times are ticks (60 = 1 second) and distances are units
    /// (10,000 = 1 metre).
    /// </summary>
    [Serializable]
    public class AttackMove
    {
        public InputButtons button = InputButtons.LeftPunch;

        /// <summary>True if Down must be held.</summary>
        public bool needsDown;

        /// <summary>True if the fighter stays low during the move, so high attacks miss.</summary>
        public bool staysLow;

        public HitLevel hitLevel = HitLevel.High;

        // "startup 10" means the move first hits on its 10th tick.
        public int startup = 10;
        public int active = 2;
        public int recovery = 10;

        public int damage = 7;
        public int chipDamage;
        public int hitstun = 19;
        public int blockstun = 12;

        /// <summary>How far the opponent slides back on a hit or a block.</summary>
        public int hitPushback = 2500;
        public int blockPushback = 2000;

        /// <summary>How far the attacker steps in during startup.</summary>
        public int stepIn = 1500;

        // The hit area is a ball in front of the fighter, measured from the feet.
        public int hitForward = 8000;
        public int hitHeight = 14500;
        public int hitRadius = 2000;

        public int TotalTicks => startup - 1 + active + recovery;

        public bool IsActive(int tick) => tick >= startup - 1 && tick < startup - 1 + active;

        /// <summary>
        /// Who recovers first, in ticks. Positive means the attacker can act first. It assumes
        /// the first active tick connects.
        /// </summary>
        public int AdvantageOnHit => hitstun - (active - 1 + recovery);
        public int AdvantageOnBlock => blockstun - (active - 1 + recovery);
    }
}
