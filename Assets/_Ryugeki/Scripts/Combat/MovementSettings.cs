using System;

namespace Ryugeki.Combat
{
    /// <summary>
    /// Movement values for one fighter. Distances use 10,000 units = 1 metre, and time uses
    /// ticks (60 = 1 second). [Serializable] lets Unity show it in the Inspector and save it.
    /// </summary>
    [Serializable]
    public class MovementSettings
    {
        // Speeds are units per tick: 367 per tick x 60 ticks = about 2.2 metres per second.
        public int walkForwardSpeed = 367;
        public int walkBackSpeed = 300;

        public int dashSpeed = 900;
        public int dashTicks = 14;
        public int dashRecoveryTicks = 4;

        public int backdashSpeed = 1000;
        public int backdashTicks = 12;
        public int backdashRecoveryTicks = 8;

        public int sidestepSpeed = 700;
        public int sidestepTicks = 13;
        public int sidestepRecoveryTicks = 4;

        public int jumpStartupTicks = 4;
        public int jumpVelocity = 1000;
        public int jumpForwardSpeed = 380;
        public int jumpBackSpeed = 330;
        public int gravity = 50;
        public int landingTicks = 3;
    }
}
