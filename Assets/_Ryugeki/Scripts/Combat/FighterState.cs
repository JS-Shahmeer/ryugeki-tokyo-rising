using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>What a fighter is doing. Juggles, knockdowns and throws are added in Phase 4.</summary>
    public enum FighterStateId : byte
    {
        Idle,
        WalkForward,
        WalkBack,
        Crouch,
        Jump,
        Sidestep,
        Dash,
        Backdash,
        Attack,
        Hitstun,
        Blockstun
    }

    public enum HitResult : byte
    {
        None,
        Hit,
        Blocked
    }

    /// <summary>
    /// The complete simulation state of one fighter. It holds only plain numbers, so copying it
    /// saves the fighter and copying it back restores it. Rollback netcode depends on that.
    /// </summary>
    public struct FighterSimState
    {
        // Position in units (10,000 = 1 metre). Y is height above the floor.
        public int X;
        public int Y;
        public int Z;

        // Direction towards the opponent (4,096 = 1). It is locked during an attack, which is
        // why a sidestep can make the attack miss.
        public int FaceX;
        public int FaceZ;

        /// <summary>True for the fighter on the left of the screen. There is no side switching.</summary>
        public bool OpponentIsRight;

        public FighterStateId State;

        /// <summary>Ticks spent in the current state. It is 0 on the first tick.</summary>
        public int StateTicks;

        public int VelocityY;

        /// <summary>Forward or back speed while in the air.</summary>
        public int AirSpeed;

        /// <summary>Ticks left before the fighter can act after landing.</summary>
        public int LandingTicks;

        /// <summary>1 = into the background, -1 = towards the camera.</summary>
        public int SidestepDirection;

        /// <summary>True while crouched, in any state. High attacks miss and the body is shorter.</summary>
        public bool IsLow;

        public int Health;

        /// <summary>Position of the current attack in the fighter's move list.</summary>
        public int MoveIndex;

        /// <summary>True only on ticks when the current attack can hit.</summary>
        public bool HitboxActive;

        /// <summary>True once the current attack has connected, so it can't hit twice.</summary>
        public bool AttackConnected;

        public int StunTicks;
        public int PushTicks;
        public int PushSpeed;

        /// <summary>The last hit taken, for effects and debugging. HitCount goes up each time.</summary>
        public HitResult LastResult;
        public int LastDamage;
        public int HitCount;

        /// <summary>Ticks since the last hit taken. Used to refill health in training.</summary>
        public int TicksSinceHit;

        public CommandState Commands;
    }
}
