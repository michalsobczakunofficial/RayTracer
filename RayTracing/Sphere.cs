using System;

using Point3 = Vec3;

public class Sphere : Hittable
{
    private Point3 center;
    private double radius;
    private Material mat;

    public Sphere(Point3 center, double radius, Material mat)
    {
        this.center = center;
        this.radius = Math.Max(0.0, radius);
        this.mat = mat;
    }

    public override bool Hit(Ray r, Interval rayT, ref HitRecord rec)
    {
        Vec3 oc = center - r.Origin();
        double a = r.Direction().LengthSquared();
        double h = Vec3Utils.Dot(r.Direction(), oc);
        double c = oc.LengthSquared() - radius * radius;

        double discriminant = h * h - a * c;
        if (discriminant < 0.0)
            return false;

        double sqrtd = Math.Sqrt(discriminant);

        // Find the nearest root that lies in the acceptable range.
        double root = (h - sqrtd) / a;
        if (!rayT.Surrounds(root))
        {
            root = (h + sqrtd) / a;
            if (!rayT.Surrounds(root))
                return false;
        }

        rec.t = root;
        rec.p = r.At(rec.t);

        Vec3 outwardNormal = (rec.p - center) / radius;
        rec.SetFaceNormal(r, outwardNormal);

        rec.mat = this.mat;

        return true;
    }
}