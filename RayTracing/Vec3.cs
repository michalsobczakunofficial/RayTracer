using System;

public struct Vec3
{
    public double e0, e1, e2;

    public Vec3(double e0, double e1, double e2)
    {
        this.e0 = e0;
        this.e1 = e1;
        this.e2 = e2;
    }

    public double X() => e0;
    public double Y() => e1;
    public double Z() => e2;

    public double this[int i]
    {
        get => (i == 0) ? e0 : (i == 1) ? e1 : e2;
        set
        {
            if (i == 0) e0 = value;
            else if (i == 1) e1 = value;
            else e2 = value;
        }
    }

    public static Vec3 operator -(Vec3 v) => new Vec3(-v.e0, -v.e1, -v.e2);

    public static Vec3 operator +(Vec3 u, Vec3 v)
        => new Vec3(u.e0 + v.e0, u.e1 + v.e1, u.e2 + v.e2);

    public static Vec3 operator -(Vec3 u, Vec3 v)
        => new Vec3(u.e0 - v.e0, u.e1 - v.e1, u.e2 - v.e2);

    public static Vec3 operator *(Vec3 u, Vec3 v)
        => new Vec3(u.e0 * v.e0, u.e1 * v.e1, u.e2 * v.e2);

    public static Vec3 operator *(double t, Vec3 v)
        => new Vec3(t * v.e0, t * v.e1, t * v.e2);

    public static Vec3 operator *(Vec3 v, double t)
        => new Vec3(v.e0 * t, v.e1 * t, v.e2 * t);

    public static Vec3 operator /(Vec3 v, double t)
        => new Vec3(v.e0 / t, v.e1 / t, v.e2 / t);

    public Vec3 AddAssign(Vec3 v)
    {
        e0 += v.e0; e1 += v.e1; e2 += v.e2;
        return this;
    }

    public Vec3 MulAssign(double t)
    {
        e0 *= t; e1 *= t; e2 *= t;
        return this;
    }

    public Vec3 DivAssign(double t) => MulAssign(1.0 / t);

    public double Length() => Math.Sqrt(LengthSquared());

    public double LengthSquared() => e0 * e0 + e1 * e1 + e2 * e2;

    public bool NearZero()
    {
        const double s = 1e-8;
        return Math.Abs(e0) < s && Math.Abs(e1) < s && Math.Abs(e2) < s;
    }

    public override string ToString() => $"{e0} {e1} {e2}";

    public static Vec3 Random()
        => new Vec3(RtWeekend.RandomDouble(), RtWeekend.RandomDouble(), RtWeekend.RandomDouble());

    public static Vec3 Random(double min, double max)
        => new Vec3(
            RtWeekend.RandomDouble(min, max),
            RtWeekend.RandomDouble(min, max),
            RtWeekend.RandomDouble(min, max));
}

public static class Vec3Utils
{
    public static Vec3 Add(Vec3 u, Vec3 v) => u + v;
    public static Vec3 Sub(Vec3 u, Vec3 v) => u - v;
    public static Vec3 Mul(Vec3 u, Vec3 v) => u * v;
    public static Vec3 Mul(double t, Vec3 v) => t * v;
    public static Vec3 Mul(Vec3 v, double t) => v * t;
    public static Vec3 Div(Vec3 v, double t) => v / t;

    public static double Dot(Vec3 u, Vec3 v)
        => u.e0 * v.e0 + u.e1 * v.e1 + u.e2 * v.e2;

    public static Vec3 Cross(Vec3 u, Vec3 v)
        => new Vec3(
            u.e1 * v.e2 - u.e2 * v.e1,
            u.e2 * v.e0 - u.e0 * v.e2,
            u.e0 * v.e1 - u.e1 * v.e0
        );

    public static Vec3 UnitVector(Vec3 v) => v / v.Length();

    public static Vec3 RandomUnitVector()
    {
        while (true)
        {
            Vec3 p = Vec3.Random(-1.0, 1.0);
            double lenSq = p.LengthSquared();

            if (1e-160 < lenSq && lenSq <= 1.0)
                return p / Math.Sqrt(lenSq);
        }
    }

    public static Vec3 RandomOnHemisphere(Vec3 normal)
    {
        Vec3 onUnitSphere = RandomUnitVector();
        return (Dot(onUnitSphere, normal) > 0.0) ? onUnitSphere : -onUnitSphere;
    }

    public static Vec3 RandomInUnitDisk()
    {
        while (true)
        {
            Vec3 p = new Vec3(
                RtWeekend.RandomDouble(-1.0, 1.0),
                RtWeekend.RandomDouble(-1.0, 1.0),
                0.0);

            if (p.LengthSquared() < 1.0)
                return p;
        }
    }

    public static Vec3 Reflect(Vec3 v, Vec3 n)
        => v - 2.0 * Dot(v, n) * n;

    public static Vec3 Refract(Vec3 uv, Vec3 n, double etaiOverEtat)
    {
        double cosTheta = Math.Min(Dot(-uv, n), 1.0);

        Vec3 rOutPerp = etaiOverEtat * (uv + cosTheta * n);
        Vec3 rOutParallel = -Math.Sqrt(Math.Abs(1.0 - rOutPerp.LengthSquared())) * n;

        return rOutPerp + rOutParallel;
    }
}
