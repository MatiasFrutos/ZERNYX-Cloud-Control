using System;
using System.Windows.Forms;
using ZERNYX.CloudControl.Forms;
using ZERNYX.CloudControl.Services;

namespace ZERNYX.CloudControl;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        DatabaseService.Initialize();
        SeedService.EnsureSeedData();

        Application.Run(new MainForm());
    }
}