public struct Interval
{
    public double Min;
    public double Max;

    public Interval(double min, double max)
    {
        Min = min;
        Max = max;
    }

    public double Size() => Max - Min;
    public bool Contains(double x) => Min <= x && x <= Max;
    public bool Surrounds(double x) => Min < x && x < Max;

    public double Clamp(double x)
    {
        if (x < Min) return Min;
        if (x > Max) return Max;
        return x;
    }

    public static readonly Interval Empty =
        new Interval(RtWeekend.Infinity, -RtWeekend.Infinity);

    public static readonly Interval Universe =
        new Interval(-RtWeekend.Infinity, RtWeekend.Infinity);
}
