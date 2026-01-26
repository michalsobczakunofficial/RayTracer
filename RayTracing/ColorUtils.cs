using System.IO;
using System.Text;
using Color = Vec3;

public static class ColorUtils
{
    private static double LinearToGamma(double linearComponent)
    {
        if (linearComponent > 0.0)
            return Math.Sqrt(linearComponent);

        return 0.0;
    }

    public static void WriteColor(TextWriter outWriter, Color pixelColor)
    {
        double r = pixelColor.X();
        double g = pixelColor.Y();
        double b = pixelColor.Z();

        r = LinearToGamma(r);
        g = LinearToGamma(g);
        b = LinearToGamma(b);

        int ir = (int)(256 * RtWeekend.Clamp(r, 0.0, 0.999));
        int ig = (int)(256 * RtWeekend.Clamp(g, 0.0, 0.999));
        int ib = (int)(256 * RtWeekend.Clamp(b, 0.0, 0.999));

        outWriter.WriteLine($"{ir} {ig} {ib}");
    }

    public static void WriteColor(System.Text.StringBuilder sb, Color pixelColor)
    {
        double r = pixelColor.X();
        double g = pixelColor.Y();
        double b = pixelColor.Z();

        r = LinearToGamma(r);
        g = LinearToGamma(g);
        b = LinearToGamma(b);

        int ir = (int)(256 * RtWeekend.Clamp(r, 0.0, 0.999));
        int ig = (int)(256 * RtWeekend.Clamp(g, 0.0, 0.999));
        int ib = (int)(256 * RtWeekend.Clamp(b, 0.0, 0.999));

        sb.Append(ir).Append(' ')
          .Append(ig).Append(' ')
          .Append(ib).Append('\n');
    }

    public static void ToRgb8(Color pixelColor, out byte r, out byte g, out byte b)
    {
        double rr = pixelColor.X();
        double gg = pixelColor.Y();
        double bb = pixelColor.Z();

        rr = LinearToGamma(rr);
        gg = LinearToGamma(gg);
        bb = LinearToGamma(bb);

        rr = RtWeekend.Clamp(rr, 0.0, 0.999);
        gg = RtWeekend.Clamp(gg, 0.0, 0.999);
        bb = RtWeekend.Clamp(bb, 0.0, 0.999);

        r = (byte)(256 * rr);
        g = (byte)(256 * gg);
        b = (byte)(256 * bb);
    }
}