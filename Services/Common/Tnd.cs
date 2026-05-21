using System.Globalization;

namespace Services.Common;

public static class Tnd
{
    public const int Scale = 3;

    public static decimal Round(decimal value) =>
        Math.Round(value, Scale, MidpointRounding.AwayFromZero);

    public static string Format(decimal value)
    {
        // Tunisian convention: 3 decimals, dot as decimal separator in data, UI can localize.
        return Round(value).ToString($"0.{new string('0', Scale)}", CultureInfo.InvariantCulture);
    }
}

