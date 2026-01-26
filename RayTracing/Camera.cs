using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using Color = Vec3;
using Point3 = Vec3;

public class Camera
{
    public double AspectRatio = 26.0/9.0;   // Ratio of image width over height
    public int ImageWidth = 1200;       // Rendered image width in pixel count
    public int SamplesPerPixel = 500;   // Count of random samples for each pixel
    public int MaxDepth = 50;
    public double Vfov = 20;

    public Point3 LookFrom = new Point3(13, 2, 3);
    public Point3 LookAt = new Point3(0, 0, 0);
    public Vec3 Vup = new Vec3(0, 1, 0);
    public double DefocusAngle = 0.6;  // Variation angle of rays through each pixel
    public double FocusDist = 10.0;    // Distance from LookFrom to plane of perfect focus

    public void Render(Hittable world)
    {
        Initialize();

        using var bmp = new Bitmap(ImageWidth, imageHeight, PixelFormat.Format24bppRgb);
        var rect = new Rectangle(0, 0, ImageWidth, imageHeight);
        BitmapData data = bmp.LockBits(rect, ImageLockMode.WriteOnly, bmp.PixelFormat);

        int stride = data.Stride;
        int bytes = stride * imageHeight;
        byte[] buffer = new byte[bytes];

        int done = 0;

        Parallel.For(0, imageHeight, j =>
        {
            for (int i = 0; i < ImageWidth; i++)
            {
                Color pixelColor = new Color(0, 0, 0);

                for (int sample = 0; sample < SamplesPerPixel; sample++)
                    pixelColor += RayColor(GetRay(i, j), world, MaxDepth);

                Color scaled = pixelSamplesScale * pixelColor;
                ColorUtils.ToRgb8(scaled, out byte r, out byte g, out byte b);

                int idx = j * stride + i * 3;
                buffer[idx + 0] = b;
                buffer[idx + 1] = g;
                buffer[idx + 2] = r;
            }

            int finished = Interlocked.Increment(ref done);

            if ((finished & 15) == 0)
                Console.Error.Write($"\rScanlines done: {finished}/{imageHeight} ");
        });

        Marshal.Copy(buffer, 0, data.Scan0, bytes);
        bmp.UnlockBits(data);

        bmp.Save("image.png", ImageFormat.Png);

        Console.Error.WriteLine("\rDone.                 ");
    }

    private int imageHeight;
    private double pixelSamplesScale;
    private Point3 center;
    private Point3 pixel00Loc;
    private Vec3 pixelDeltaU;
    private Vec3 pixelDeltaV;
    private Vec3 defocusDiskU;
    private Vec3 defocusDiskV;
    private Vec3 u, v, w;

    private void Initialize()
    {
        imageHeight = (int)(ImageWidth / AspectRatio);
        imageHeight = (imageHeight < 1) ? 1 : imageHeight;

        pixelSamplesScale = 1.0 / SamplesPerPixel;

        center = LookFrom;

        // Determine viewport dimensions.
        double theta = RtWeekend.DegreesToRadians(Vfov);
        double h = Math.Tan(theta / 2.0);

        double viewportHeight = 2.0 * h * FocusDist;
        double viewportWidth = viewportHeight * ((double)ImageWidth / imageHeight);

        // Calculate the u, v, w unit basis vectors for the camera coordinate frame.
        w = Vec3Utils.UnitVector(LookFrom - LookAt);
        u = Vec3Utils.UnitVector(Vec3Utils.Cross(Vup, w));
        v = Vec3Utils.Cross(w, u);

        // Calculate the vectors across the horizontal and down the vertical viewport edges.
        Vec3 viewportU = viewportWidth * u;
        Vec3 viewportV = viewportHeight * (-v);

        // Calculate the horizontal and vertical delta vectors to the next pixel.
        pixelDeltaU = viewportU / ImageWidth;
        pixelDeltaV = viewportV / imageHeight;

        // Calculate the location of the upper left pixel.
        Vec3 viewportUpperLeft =
            center
            - (FocusDist * w)
            - viewportU / 2.0
            - viewportV / 2.0;

        pixel00Loc = viewportUpperLeft + 0.5 * (pixelDeltaU + pixelDeltaV);

        // Calculate the camera defocus disk basis vectors.
        double defocusRadius = FocusDist * Math.Tan(RtWeekend.DegreesToRadians(DefocusAngle / 2.0));
        defocusDiskU = u * defocusRadius;
        defocusDiskV = v * defocusRadius;
    }

    private Point3 DefocusDiskSample()
    {
        // Returns a random point in the camera defocus disk.
        Vec3 p = Vec3Utils.RandomInUnitDisk();
        return center + (p.X() * defocusDiskU) + (p.Y() * defocusDiskV);
    }


    private Ray GetRay(int i, int j)
    {
        // Construct a camera ray originating from the defocus disk and directed at a randomly
        // sampled point around the pixel location i, j.

        Vec3 offset = SampleSquare();

        Vec3 pixelSample =
            pixel00Loc
            + ((i + offset.X()) * pixelDeltaU)
            + ((j + offset.Y()) * pixelDeltaV);

        Point3 rayOrigin = (DefocusAngle <= 0.0) ? center : DefocusDiskSample();
        Vec3 rayDirection = pixelSample - rayOrigin;

        return new Ray(rayOrigin, rayDirection);
    }


    private Vec3 SampleSquare()
    {
        // Returns the vector to a random point in the [-.5,-.5]-[+.5,+.5] unit square.
        return new Vec3(RtWeekend.RandomDouble() - 0.5,
                        RtWeekend.RandomDouble() - 0.5,
                        0.0);
    }

    private Color RayColor(Ray r, Hittable world, int depth)
    {
        if (depth <= 0)
            return new Color(0, 0, 0);

        Color attenuationAccum = new Color(1, 1, 1);
        Ray currentRay = r;

        for (int bounce = 0; bounce < depth; bounce++)
        {
            HitRecord rec = default;

            if (world.Hit(currentRay, new Interval(0.001, RtWeekend.Infinity), ref rec))
            {
                Ray scattered;
                Color attenuation;

                if (rec.mat.Scatter(currentRay, rec, out attenuation, out scattered))
                {
                    attenuationAccum = attenuationAccum * attenuation;
                    currentRay = scattered;
                    continue;
                }

                return new Color(0, 0, 0);
            }
            else
            {
                Vec3 unitDirection = Vec3Utils.UnitVector(currentRay.Direction());
                double a = 0.5 * (unitDirection.Y() + 1.0);

                Color sky =
                    (1.0 - a) * new Color(1.0, 1.0, 1.0)
                    + a * new Color(0.5, 0.7, 1.0);

                return attenuationAccum * sky;
            }
        }

        // If we've exceeded the ray bounce limit, no more light is gathered.
        return new Color(0, 0, 0);
    }

}
