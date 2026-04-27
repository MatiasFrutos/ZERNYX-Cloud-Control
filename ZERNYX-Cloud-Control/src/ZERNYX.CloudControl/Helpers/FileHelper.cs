namespace ZERNYX.CloudControl.Helpers;

public static class FileHelper
{
    public static string AppDataFolder()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ZERNYX",
            "CloudControl"
        );

        Directory.CreateDirectory(folder);
        return folder;
    }

    public static string ReportsFolder()
    {
        string folder = Path.Combine(AppDataFolder(), "Reports");
        Directory.CreateDirectory(folder);
        return folder;
    }
}