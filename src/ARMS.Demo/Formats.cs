using System.Globalization;
using ARMS.Core;

namespace ARMS.Demo;

/// <summary>Formatting used across the pages. Invariant culture keeps the numbers identical everywhere.</summary>
public static class Formats
{
    public static string Money(decimal value) =>
        value.ToString("N0", CultureInfo.InvariantCulture) + " EGP";

    public static string Money2(decimal value) =>
        value.ToString("N2", CultureInfo.InvariantCulture) + " EGP";

    public static string Days(int value) => value == 1 ? "1 day" : value + " days";

    public static string Date(DateOnly value) => value.ToString("d MMM yyyy", CultureInfo.InvariantCulture);

    public static string Score(double? value) =>
        value is null ? "n/a" : value.Value.ToString("0.00", CultureInfo.InvariantCulture);

    public static string Percent(double? value) =>
        value is null ? "n/a" : (value.Value * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%";

    public static string Stage(ApplicationStage stage) => stage.ToString();
}
