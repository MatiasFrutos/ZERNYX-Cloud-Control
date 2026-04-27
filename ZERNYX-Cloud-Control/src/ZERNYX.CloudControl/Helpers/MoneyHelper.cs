using System.Globalization;

namespace ZERNYX.CloudControl.Helpers;

public static class MoneyHelper
{
    public static string Format(decimal value, string currency = "USD")
    {
        return currency.ToUpperInvariant() switch
        {
            "ARS" => "$ " + value.ToString("N2", CultureInfo.GetCultureInfo("es-AR")),
            "USD" => "USD " + value.ToString("N2", CultureInfo.InvariantCulture),
            _ => currency + " " + value.ToString("N2", CultureInfo.InvariantCulture)
        };
    }
}