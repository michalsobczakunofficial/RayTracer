using System;
using Point3 = Vec3;
using Color = Vec3;

class Program
{
    static void Main()
    {
        HittableList world = new HittableList();

        // Ground
        Material groundMaterial = new Lambertian(new Color(0.5, 0.5, 0.5));
        world.Add(new Sphere(new Point3(0, -1000, 0), 1000, groundMaterial));

        // Random small spheres
        for (int a = -11; a < 11; a++)
        {
            for (int b = -11; b < 11; b++)
            {
                double chooseMat = RtWeekend.RandomDouble();
                Point3 center = new Point3(
                    a + 0.9 * RtWeekend.RandomDouble(),
                    0.2,
                    b + 0.9 * RtWeekend.RandomDouble()
                );

                if ((center - new Point3(4, 0.2, 0)).Length() > 0.9)
                {
                    Material sphereMaterial;

                    if (chooseMat < 0.8)
                    {
                        // diffuse
                        Color albedo =
                            new Color(
                                RtWeekend.RandomDouble(),
                                RtWeekend.RandomDouble(),
                                RtWeekend.RandomDouble())
                            *
                            new Color(
                                RtWeekend.RandomDouble(),
                                RtWeekend.RandomDouble(),
                                RtWeekend.RandomDouble());

                        sphereMaterial = new Lambertian(albedo);
                        world.Add(new Sphere(center, 0.2, sphereMaterial));
                    }
                    else if (chooseMat < 0.95)
                    {
                        // metal
                        Color albedo = new Color(
                            RtWeekend.RandomDouble(0.5, 1.0),
                            RtWeekend.RandomDouble(0.5, 1.0),
                            RtWeekend.RandomDouble(0.5, 1.0));

                        double fuzz = RtWeekend.RandomDouble(0.0, 0.5);
                        sphereMaterial = new Metal(albedo, fuzz);
                        world.Add(new Sphere(center, 0.2, sphereMaterial));
                    }
                    else
                    {
                        // glass
                        sphereMaterial = new Dielectric(1.5);
                        world.Add(new Sphere(center, 0.2, sphereMaterial));
                    }
                }
            }
        }

        // Three big spheres
        Material material1 = new Dielectric(1.5);
        world.Add(new Sphere(new Point3(0, 1, 0), 1.0, material1));

        Material material2 = new Lambertian(new Color(0.4, 0.2, 0.1));
        world.Add(new Sphere(new Point3(-4, 1, 0), 1.0, material2));

        Material material3 = new Metal(new Color(0.7, 0.6, 0.5), 0.0);
        world.Add(new Sphere(new Point3(4, 1, 0), 1.0, material3));

        // Camera
        Camera cam = new Camera();

        cam.AspectRatio = 16.0 / 9.0;
        cam.ImageWidth = 1200;
        cam.SamplesPerPixel = 500;
        cam.MaxDepth = 50;

        cam.Vfov = 20;
        cam.LookFrom = new Point3(13, 2, 3);
        cam.LookAt = new Point3(0, 0, 0);
        cam.Vup = new Vec3(0, 1, 0);

        cam.DefocusAngle = 0.6;
        cam.FocusDist = 10.0;

        cam.Render(world);
    }
}
