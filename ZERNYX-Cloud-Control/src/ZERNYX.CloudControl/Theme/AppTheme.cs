using System.Drawing;
using System.Windows.Forms;

namespace ZERNYX.CloudControl.Theme;

public static class AppTheme
{
    public static void ApplyForm(Form form)
    {
        form.BackColor = AppColors.Background;
        form.Font = AppFonts.Body;
        form.ForeColor = AppColors.Text;
        form.StartPosition = FormStartPosition.CenterScreen;
    }

    public static void ApplyPanel(Panel panel)
    {
        panel.BackColor = AppColors.Surface;
        panel.ForeColor = AppColors.Text;
    }

    public static Label Label(string text, Font? font = null, Color? color = null)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = font ?? AppFonts.Body,
            ForeColor = color ?? AppColors.Text
        };
    }

    public static Button Button(string text, bool primary = false)
    {
        Button button = new()
        {
            Text = text,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = AppFonts.BodyBold,
            BackColor = primary ? AppColors.Primary : AppColors.Surface,
            ForeColor = primary ? Color.White : AppColors.Text,
            Padding = new Padding(12, 0, 12, 0)
        };

        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = primary ? AppColors.Primary : AppColors.Border;

        return button;
    }
}