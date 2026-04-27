using System.Windows.Forms;

namespace ZERNYX.CloudControl.Helpers;

public static class UiHelper
{
    public static void Info(string message)
    {
        MessageBox.Show(message, "ZERNYX Cloud Control", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Error(string message)
    {
        MessageBox.Show(message, "ZERNYX Cloud Control", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirm(string message)
    {
        return MessageBox.Show(
            message,
            "ZERNYX Cloud Control",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        ) == DialogResult.Yes;
    }
}