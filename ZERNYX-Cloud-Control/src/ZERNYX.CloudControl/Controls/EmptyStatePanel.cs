using System.Windows.Forms;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Controls;

public class EmptyStatePanel : Panel
{
    public EmptyStatePanel(string title, string message)
    {
        Dock = DockStyle.Fill;
        BackColor = AppColors.Surface;
        Padding = new Padding(20);

        Label titleLabel = new()
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 34,
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.Text
        };

        Label messageLabel = new()
        {
            Text = message,
            Dock = DockStyle.Top,
            Height = 60,
            Font = AppFonts.Body,
            ForeColor = AppColors.Muted
        };

        Controls.Add(messageLabel);
        Controls.Add(titleLabel);
    }
}