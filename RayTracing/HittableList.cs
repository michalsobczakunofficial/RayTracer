using System.Collections.Generic;

public class HittableList : Hittable
{
    public List<Hittable> objects = new();

    public void Clear() => objects.Clear();
    public void Add(Hittable obj) => objects.Add(obj);

    public override bool Hit(Ray r, Interval rayT, ref HitRecord rec)
    {
        HitRecord tempRec = default;
        bool hitAnything = false;
        double closestSoFar = rayT.Max;

        foreach (Hittable obj in objects)
        {
            Interval range = new Interval(rayT.Min, closestSoFar);
            if (obj.Hit(r, range, ref tempRec))
            {
                hitAnything = true;
                closestSoFar = tempRec.t;
                rec = tempRec;
            }
        }

        return hitAnything;
    }
}
