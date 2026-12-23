using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>What a fighter is doing. Attacks and hit reactions are added in Phases 3 and 4.</summary>
    public enum FighterStateId : byte
    {
        Idle,
        WalkForward,
        WalkBack,
        Crouch,
        Jump,
        Sidestep,
        Dash,
        Backdash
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

        // Direction towards the opponent (4,096 = 1).
        public int FaceX;
        public int FaceZ;

        /// <summary>True for the fighter on the left of the screen. Phase 2 has no side switching.</summary>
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

        public CommandState Commands;
    }
}
