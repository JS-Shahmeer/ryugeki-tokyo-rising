namespace Ryugeki.Combat.States
{
    public sealed class IdleState : FighterStateBehaviour
    {
        public override bool CanAct => true;
        public override void Tick(ref FighterSimState fighter, MovementSettings settings, int opponentX, int opponentZ) { }
    }

    public sealed class CrouchState : FighterStateBehaviour
    {
        public override bool CanAct => true;
        public override void Tick(ref FighterSimState fighter, MovementSettings settings, int opponentX, int opponentZ) { }
    }

    public sealed class WalkState : FighterStateBehaviour
    {
        private readonly int direction;
        public WalkState(int direction) => this.direction = direction;
        public override bool CanAct => true;

        public override void Tick(ref FighterSimState fighter, MovementSettings settings, int opponentX, int opponentZ) =>
            MoveForward(ref fighter, direction > 0 ? settings.walkForwardSpeed : -settings.walkBackSpeed);
    }
}
