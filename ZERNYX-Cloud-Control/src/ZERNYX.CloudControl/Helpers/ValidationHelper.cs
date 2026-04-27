namespace ZERNYX.CloudControl.Helpers;

public static class ValidationHelper
{
    public static bool IsEmpty(string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static decimal ToDecimal(string? value)
    {
        if (decimal.TryParse(value, out decimal result))
        {
            return result;
        }

        return 0;
    }
}