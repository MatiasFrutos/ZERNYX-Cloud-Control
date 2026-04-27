namespace ZERNYX.CloudControl.Helpers;

public static class DateHelper
{
    public static string CurrentMonthKey()
    {
        return DateTime.Now.ToString("yyyy-MM");
    }

    public static string FriendlyDate(DateTime date)
    {
        return date.ToString("dd/MM/yyyy HH:mm");
    }
}