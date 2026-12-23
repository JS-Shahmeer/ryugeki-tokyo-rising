namespace Ryugeki.Combat.States
{
    /// <summary>
    /// Base class for the logic of one state. "abstract" means it can't be used directly, only
    /// extended. "ref" passes the fighter itself instead of a copy, so changes are kept.
    /// </summary>
    public abstract class FighterStateBehaviour
    {
        /// <summary>True if the player can start a new action from this state.</summary>
        public virtual bool CanAct => false;

        public abstract void Tick(ref FighterSimState fighter, MovementSettings settings,
            int opponentX, int opponentZ);

        /// <summary>Moves towards the opponent (positive) or away (negative).</summary>
        protected static void MoveForward(ref FighterSimState fighter, int distance)
        {
            fighter.X += FixedMath.Along(fighter.FaceX, distance);
            fighter.Z += FixedMath.Along(fighter.FaceZ, distance);
        }
    }
}
