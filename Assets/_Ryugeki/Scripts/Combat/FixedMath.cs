namespace Ryugeki.Combat
{
    /// <summary>
    /// Whole-number maths for the fight simulation. Decimal (float) results can differ slightly
    /// between devices, which would break online play later. Whole numbers never do.
    /// Units: 10,000 = 1 metre. Directions: 4,096 = a length of 1.
    /// </summary>
    public static class FixedMath
    {
        public const int UnitsPerMetre = 10000;
        public const int DirectionOne = 4096;

        /// <summary>Square root, rounded down.</summary>
        public static long Sqrt(long value)
        {
            if (value <= 0) return 0;

            long result = 0;
            long bit = 1L << 62;
            while (bit > value) bit >>= 2;

            while (bit != 0)
            {
                if (value >= result + bit)
                {
                    value -= result + bit;
                    result = (result >> 1) + bit;
                }
                else
                {
                    result >>= 1;
                }
                bit >>= 2;
            }
            return result;
        }

        public static int Length(int x, int z) => (int)Sqrt((long)x * x + (long)z * z);

        /// <summary>Divides and rounds to nearest, the same way for positive and negative numbers.</summary>
        public static int DivideRounded(long value, long divisor) =>
            (int)(value >= 0 ? (value + divisor / 2) / divisor : -((-value + divisor / 2) / divisor));

        /// <summary>Moves a distance along a direction and returns the change on one axis.</summary>
        public static int Along(int direction, int distance) =>
            DivideRounded((long)direction * distance, DirectionOne);

        public static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
    }
}
