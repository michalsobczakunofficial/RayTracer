using System;

public static class RtWeekend
{
    public const double Infinity = double.PositiveInfinity;
    public const double Pi = 3.1415926535897932385;

    public static double DegreesToRadians(double degrees)
        => degrees * Pi / 180.0;

    private static readonly Random rng = new Random();
    public static double RandomDouble()
        => rng.NextDouble();

    public static double RandomDouble(double min, double max)
        => min + (max - min) * RandomDouble();

    public static double Clamp(double x, double min, double max)
    {
        if (x < min) return min;
        if (x > max) return max;
        return x;
    }
}
