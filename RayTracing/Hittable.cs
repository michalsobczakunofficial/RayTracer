using System;

using Point3 = Vec3;

public struct HitRecord
{
    public Point3 p;
    public Vec3 normal;
    public double t;
    public bool frontFace;
    public Material mat;

    public void SetFaceNormal(Ray r, Vec3 outwardNormal)
    {
        frontFace = Vec3Utils.Dot(r.Direction(), outwardNormal) < 0.0;
        normal = frontFace ? outwardNormal : -outwardNormal;
    }
}

public abstract class Hittable
{
    public abstract bool Hit(Ray r, Interval rayT, ref HitRecord rec);
}

