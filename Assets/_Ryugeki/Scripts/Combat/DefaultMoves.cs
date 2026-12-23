using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>
    /// Starting frame data for the basic attacks. The scene builder copies it into MoveData
    /// assets, and from then on the assets are what the game uses. Tests use it directly.
    /// </summary>
    public static class DefaultMoves
    {
        public static readonly string[] Names =
        {
            "Jab", "Straight", "FrontKick", "Roundhouse", "LowJab", "Uppercut", "ShinKick", "Sweep"
        };

        public static AttackMove[] Create() => new[]
        {
            new AttackMove(), // The jab is the default values of AttackMove.
            new AttackMove
            {
                button = InputButtons.RightPunch, startup = 12, active = 2, recovery = 14,
                damage = 12, chipDamage = 1, hitstun = 21, blockstun = 14,
                hitPushback = 3500, blockPushback = 3000, stepIn = 2500,
                hitForward = 9000, hitHeight = 14500, hitRadius = 2200
            },
            new AttackMove
            {
                button = InputButtons.LeftKick, hitLevel = HitLevel.Mid, startup = 15, active = 3, recovery = 16,
                damage = 16, chipDamage = 2, hitstun = 22, blockstun = 11,
                hitPushback = 5000, blockPushback = 4500, stepIn = 3000,
                hitForward = 10500, hitHeight = 10000, hitRadius = 2500
            },
            new AttackMove
            {
                button = InputButtons.RightKick, startup = 17, active = 3, recovery = 18,
                damage = 20, chipDamage = 2, hitstun = 28, blockstun = 13,
                hitPushback = 7000, blockPushback = 5000, stepIn = 2500,
                hitForward = 11000, hitHeight = 14500, hitRadius = 2800
            },
            new AttackMove
            {
                button = InputButtons.LeftPunch, needsDown = true, staysLow = true, hitLevel = HitLevel.Low,
                startup = 10, active = 2, recovery = 12, damage = 6, hitstun = 17, blockstun = 10,
                hitPushback = 2000, blockPushback = 1800, stepIn = 0,
                hitForward = 8500, hitHeight = 7500, hitRadius = 2000
            },
            new AttackMove
            {
                button = InputButtons.RightPunch, needsDown = true, hitLevel = HitLevel.Mid,
                startup = 15, active = 2, recovery = 20, damage = 17, chipDamage = 2, hitstun = 26, blockstun = 11,
                hitPushback = 3000, blockPushback = 2500, stepIn = 2000,
                hitForward = 7500, hitHeight = 12000, hitRadius = 2600
            },
            new AttackMove
            {
                button = InputButtons.LeftKick, needsDown = true, staysLow = true, hitLevel = HitLevel.Low,
                startup = 14, active = 2, recovery = 17, damage = 9, chipDamage = 1, hitstun = 18, blockstun = 7,
                hitPushback = 2500, blockPushback = 2000, stepIn = 1000,
                hitForward = 10000, hitHeight = 2500, hitRadius = 2200
            },
            new AttackMove
            {
                button = InputButtons.RightKick, needsDown = true, staysLow = true, hitLevel = HitLevel.Low,
                startup = 20, active = 3, recovery = 24, damage = 15, chipDamage = 1, hitstun = 28, blockstun = 12,
                hitPushback = 4000, blockPushback = 3000, stepIn = 1500,
                hitForward = 11000, hitHeight = 2500, hitRadius = 2600
            }
        };
    }
}
