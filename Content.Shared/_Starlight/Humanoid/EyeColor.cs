// ReSharper disable once CheckNamespace
namespace Content.Shared.Humanoid;

public static class EyeColor
{
    public const float ShadekinBrightness = 1.0f;
    public const float MinExperimentBrightness = 1f;
    public const float BrighteyeBrightness = 1;

    public static bool VerifyBrighteye(Color color)
    {
        var colorHsv = Color.ToHsv(color);

        if (colorHsv.Z < BrighteyeBrightness)
            return false;

        return true;
    }

    public static Color MakeBrighteyeValid(Color color)
    {
        var hsv = Color.ToHsv(color);

        hsv.Z = BrighteyeBrightness;

        return Color.FromHsv(hsv);
    }

    public static bool VerifyShadekin(Color color)
    {
        var colorHsv = Color.ToHsv(color);

        if (colorHsv.Z > ShadekinBrightness)
            return false;

        return true;
    }

    public static Color MakeShadekinValid(Color color)
    {
        var hsv = Color.ToHsv(color);

        hsv.Z = Math.Clamp(hsv.Z, 0, ShadekinBrightness);

        return Color.FromHsv(hsv);
    }

    public static bool VerifyFullWhite(Color color)
    {
        return color == Color.White;
    }

    public static Color MakeFullWhiteValid(Color color)
    {
        return Color.White;
    }

    public static bool VerifyExperimentColor(Color color, bool? glow) =>
        color.R >= MinExperimentBrightness &&
        color.G >= MinExperimentBrightness &&
        color.B >= MinExperimentBrightness &&
        (glow ?? false);

    public static Color ClosestExperimentColor(Color color) =>
        new( MathF.Max(color.R, MinExperimentBrightness),
            MathF.Max(color.G, MinExperimentBrightness),
            MathF.Max(color.B, MinExperimentBrightness));

    public static bool VerifyEyeColor(HumanoidEyeColor type, Color color, bool? glow = null)
    {
        return type switch
        {
            HumanoidEyeColor.Shadekin => VerifyShadekin(color),
            HumanoidEyeColor.FullWhite => VerifyFullWhite(color),
            HumanoidEyeColor.Experiment => VerifyExperimentColor(color, glow),
            _ => false,
        };
    }

    public static Color ValidEyeColor(HumanoidEyeColor type, Color color)
    {
        return type switch
        {
            HumanoidEyeColor.Shadekin => MakeShadekinValid(color),
            HumanoidEyeColor.FullWhite => MakeFullWhiteValid(color),
            HumanoidEyeColor.Experiment => ClosestExperimentColor(color),
            _ => color
        };
    }

    public static bool? ValidEyeGlow(HumanoidEyeColor type, bool? glow)
    {
        return type switch
        {
            HumanoidEyeColor.Experiment => true,
            _ => glow
        };
    }
}

public enum HumanoidEyeColor : byte
{
    Standard,
    Shadekin,
    FullWhite,
    Experiment,
}

[ByRefEvent]
public record struct EyeColorInitEvent();
