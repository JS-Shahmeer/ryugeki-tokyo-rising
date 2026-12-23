using System;

namespace Ryugeki.Controls
{
    /// <summary>
    /// Everything a player can press in one tick, packed into one number.
    /// [Flags] lets several values be combined, for example Right | Up.
    /// Left and Right mean screen directions, not forward and back.
    /// </summary>
    [Flags]
    public enum InputButtons : ushort
    {
        None = 0,
        Left = 1 << 0,
        Right = 1 << 1,
        Up = 1 << 2,
        Down = 1 << 3,
        Dash = 1 << 4,
        LeftPunch = 1 << 5,
        RightPunch = 1 << 6,
        LeftKick = 1 << 7,
        RightKick = 1 << 8,

        AnyAttack = LeftPunch | RightPunch | LeftKick | RightKick
    }
}
