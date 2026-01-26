using Point3 = Vec3;

public readonly struct Ray
{
    private readonly Point3 orig;
    private readonly Vec3 dir;

    public Ray(Point3 origin, Vec3 direction)
    {
        orig = origin;
        dir = direction;
    }

    public Point3 Origin() => orig;
    public Vec3 Direction() => dir;

    public Point3 At(double t) => orig + t * dir;
}
