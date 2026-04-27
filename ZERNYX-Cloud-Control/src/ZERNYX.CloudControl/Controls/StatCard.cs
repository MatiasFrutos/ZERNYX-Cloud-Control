using System.Drawing;
using System.Windows.Forms;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Controls;

public class StatCard : Panel
{
    private readonly Label _title;
    private readonly Label _value;
    private readonly Label _caption;

    public StatCard()
    {
        Width = 230;
        Height = 128;
        BackColor = AppColors.Surface;
        Padding = new Padding(16, 14, 16, 12);
        Margin = new Padding(0, 0, 14, 14);

        _title = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 26,
            Font = AppFonts.Small,
            ForeColor = AppColors.Muted,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _value = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 44,
            Font = AppFonts.Metric,
            ForeColor = AppColors.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _caption = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Font = AppFonts.Small,
            ForeColor = AppColors.Muted,
            TextAlign = ContentAlignment.TopLeft
        };

        Controls.Add(_caption);
        Controls.Add(_value);
        Controls.Add(_title);
    }

    public void SetData(string title, string value, string caption)
    {
        _title.Text = title;
        _value.Text = value;
        _caption.Text = caption;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using Pen pen = new(AppColors.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}