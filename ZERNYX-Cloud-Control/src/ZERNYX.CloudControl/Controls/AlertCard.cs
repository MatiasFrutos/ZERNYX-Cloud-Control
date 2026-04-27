using System.Drawing;
using System.Windows.Forms;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Controls;

public class AlertCard : Panel
{
    public AlertCard(string severity, string title, string resource, string recommendation)
    {
        Height = 92;
        Dock = DockStyle.Top;
        BackColor = AppColors.Surface;
        Padding = new Padding(14);
        Margin = new Padding(0, 0, 0, 10);

        Color severityColor = severity switch
        {
            "Crítico" => AppColors.Danger,
            "Medio" => AppColors.Warning,
            _ => AppColors.Primary
        };

        Label titleLabel = new()
        {
            Text = $"{severity} · {title}",
            Dock = DockStyle.Top,
            Height = 24,
            Font = AppFonts.BodyBold,
            ForeColor = severityColor
        };

        Label resourceLabel = new()
        {
            Text = $"Recurso: {resource}",
            Dock = DockStyle.Top,
            Height = 20,
            Font = AppFonts.Small,
            ForeColor = AppColors.Text
        };

        Label recommendationLabel = new()
        {
            Text = recommendation,
            Dock = DockStyle.Fill,
            Font = AppFonts.Small,
            ForeColor = AppColors.Muted
        };

        Controls.Add(recommendationLabel);
        Controls.Add(resourceLabel);
        Controls.Add(titleLabel);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using Pen pen = new(AppColors.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}