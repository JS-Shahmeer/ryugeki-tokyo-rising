using Ryugeki.Controls;

namespace Ryugeki.Combat
{
    /// <summary>
    /// Decides whether an attack connects and what happens then. A hitbox is the ball that deals
    /// damage. A hurtbox is the upright cylinder around a body that can be hit.
    /// </summary>
    public static class HitboxSystem
    {
        public const int HurtRadius = 3000;
        public const int StandingHeight = 18000;
        public const int LowHeight = 10800;

        /// <summary>The slide after a hit is spread over this many ticks.</summary>
        private const int PushTicks = 8;

        public static int HurtHeight(in FighterSimState fighter) => fighter.IsLow ? LowHeight : StandingHeight;

        /// <summary>The centre of the attack's hitbox in the world.</summary>
        public static void GetHitboxCentre(in FighterSimState attacker, AttackMove move, out int x, out int y, out int z)
        {
            x = attacker.X + FixedMath.Along(attacker.FaceX, move.hitForward);
            y = attacker.Y + move.hitHeight;
            z = attacker.Z + FixedMath.Along(attacker.FaceZ, move.hitForward);
        }

        public static HitResult Check(in FighterSimState attacker, FighterConfig attackerConfig,
            in FighterSimState defender, in FighterCommand defenderCommand)
        {
            if (!attacker.HitboxActive) return HitResult.None;

            AttackMove move = attackerConfig.Moves[attacker.MoveIndex];
            if (move.hitLevel == HitLevel.High && defender.IsLow) return HitResult.None;

            GetHitboxCentre(in attacker, move, out int x, out int y, out int z);
            if (y + move.hitRadius < defender.Y) return HitResult.None;
            if (y - move.hitRadius > defender.Y + HurtHeight(in defender)) return HitResult.None;

            long offsetX = defender.X - x;
            long offsetZ = defender.Z - z;
            long reach = move.hitRadius + HurtRadius;
            if (offsetX * offsetX + offsetZ * offsetZ > reach * reach) return HitResult.None;

            return IsBlocked(move.hitLevel, in defender, in defenderCommand) ? HitResult.Blocked : HitResult.Hit;
        }

        /// <summary>Holding back blocks high and mid attacks. Down and back blocks lows.</summary>
        private static bool IsBlocked(HitLevel level, in FighterSimState defender, in FighterCommand command)
        {
            bool canBlock = defender.State == FighterStateId.Blockstun || FighterStateMachine.CanAct(in defender);
            if (!canBlock || defender.Y > 0 || command.Move >= 0) return false;
            return level == HitLevel.Low ? command.Crouch : !command.Crouch;
        }

        public static void Apply(HitResult result, ref FighterSimState attacker, FighterConfig attackerConfig,
            ref FighterSimState defender, in FighterCommand defenderCommand)
        {
            if (result == HitResult.None) return;

            AttackMove move = attackerConfig.Moves[attacker.MoveIndex];
            attacker.AttackConnected = true;

            bool blocked = result == HitResult.Blocked;
            bool wasLow = defender.IsLow;
            FighterStateMachine.ChangeState(ref defender, blocked ? FighterStateId.Blockstun : FighterStateId.Hitstun);
            defender.IsLow = blocked ? defenderCommand.Crouch : wasLow;
            defender.HitboxActive = false;
            defender.StunTicks = blocked ? move.blockstun : move.hitstun;
            defender.PushTicks = PushTicks;
            defender.PushSpeed = (blocked ? move.blockPushback : move.hitPushback) / PushTicks;
            defender.VelocityY = 0;
            defender.AirSpeed = 0;
            defender.LandingTicks = 0;

            int damage = DamageCalculator.Calculate(move, blocked, defender.Health);
            defender.Health -= damage;
            defender.LastDamage = damage;
            defender.LastResult = result;
            defender.HitCount++;
            defender.TicksSinceHit = 0;
        }
    }
}
