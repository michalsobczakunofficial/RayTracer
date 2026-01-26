using Color = Vec3;

public abstract class Material
{
    public virtual bool Scatter(Ray rIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        attenuation = new Color(0, 0, 0);
        scattered = new Ray(new Vec3(0, 0, 0), new Vec3(0, 0, 0));
        return false;
    }
}

public class Lambertian : Material
{
    private readonly Color albedo;

    public Lambertian(Color albedo)
    {
        this.albedo = albedo;
    }

    public override bool Scatter(Ray rIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        Vec3 scatterDirection = rec.normal + Vec3Utils.RandomUnitVector();

        if (scatterDirection.NearZero())
            scatterDirection = rec.normal;

        scattered = new Ray(rec.p, scatterDirection);
        attenuation = albedo;
        return true;
    }
}

public class Metal : Material
{
    private readonly Color albedo;
    private readonly double fuzz;

    public Metal(Color albedo, double fuzz)
    {
        this.albedo = albedo;
        this.fuzz = (fuzz < 1.0) ? fuzz : 1.0;
    }

    public override bool Scatter(Ray rIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        Vec3 reflected = Vec3Utils.Reflect(rIn.Direction(), rec.normal);
        reflected = Vec3Utils.UnitVector(reflected) + (fuzz * Vec3Utils.RandomUnitVector());

        scattered = new Ray(rec.p, reflected);
        attenuation = albedo;

        return Vec3Utils.Dot(scattered.Direction(), rec.normal) > 0.0;
    }
}

public class Dielectric : Material
{
    private readonly double refractionIndex;

    public Dielectric(double refractionIndex)
    {
        this.refractionIndex = refractionIndex;
    }

    public override bool Scatter(Ray rIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        attenuation = new Color(1.0, 1.0, 1.0);

        double ri = rec.frontFace ? (1.0 / refractionIndex) : refractionIndex;

        Vec3 unitDirection = Vec3Utils.UnitVector(rIn.Direction());
        double cosTheta = Math.Min(Vec3Utils.Dot(-unitDirection, rec.normal), 1.0);
        double sinTheta = Math.Sqrt(1.0 - cosTheta * cosTheta);

        bool cannotRefract = (ri * sinTheta) > 1.0;

        Vec3 direction;
        if (cannotRefract || Reflectance(cosTheta, ri) > RtWeekend.RandomDouble())
            direction = Vec3Utils.Reflect(unitDirection, rec.normal);
        else
            direction = Vec3Utils.Refract(unitDirection, rec.normal, ri);

        scattered = new Ray(rec.p, direction);
        return true;
    }

    private static double Reflectance(double cosine, double refractionIndex)
    {
        // Schlick's approximation for reflectance.
        double r0 = (1.0 - refractionIndex) / (1.0 + refractionIndex);
        r0 = r0 * r0;
        return r0 + (1.0 - r0) * Math.Pow(1.0 - cosine, 5.0);
    }
}