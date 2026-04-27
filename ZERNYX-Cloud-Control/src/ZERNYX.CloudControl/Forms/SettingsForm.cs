using System.Windows.Forms;
using ZERNYX.CloudControl.Helpers;
using ZERNYX.CloudControl.Models;
using ZERNYX.CloudControl.Services;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class SettingsForm : UserControl
{
    private readonly TextBox _company = new();
    private readonly TextBox _currency = new();
    private readonly TextBox _warning = new();
    private readonly TextBox _critical = new();
    private readonly TextBox _consultant = new();

    public SettingsForm()
    {
        BackColor = AppColors.Background;
        Padding = new Padding(0, 10, 0, 0);

        Panel card = new()
        {
            Width = 520,
            Height = 360,
            BackColor = AppColors.Surface,
            Padding = new Padding(22),
            Dock = DockStyle.Top
        };

        AddInput(card, "Empresa / Cliente", _company, 20);
        AddInput(card, "Moneda", _currency, 76);
        AddInput(card, "Umbral de advertencia", _warning, 132);
        AddInput(card, "Umbral crítico", _critical, 188);
        AddInput(card, "Consultor / Marca", _consultant, 244);

        Button save = AppTheme.Button("Guardar configuración", true);
        save.Left = 22;
        save.Top = 300;
        save.Width = 180;
        save.Click += (_, _) => Save();

        card.Controls.Add(save);

        Controls.Add(card);

        LoadSettings();
    }

    private void AddInput(Control parent, string label, TextBox box, int top)
    {
        Label lbl = new()
        {
            Text = label,
            Left = 22,
            Top = top,
            Width = 430,
            Height = 20,
            Font = AppFonts.Small,
            ForeColor = AppColors.Muted
        };

        box.Left = 22;
        box.Top = top + 22;
        box.Width = 430;
        box.Height = 28;

        parent.Controls.Add(lbl);
        parent.Controls.Add(box);
    }

    private void LoadSettings()
    {
        CompanySettings settings = SettingsService.Get();

        _company.Text = settings.CompanyName;
        _currency.Text = settings.Currency;
        _warning.Text = settings.WarningThreshold.ToString("0.##");
        _critical.Text = settings.CriticalThreshold.ToString("0.##");
        _consultant.Text = settings.ConsultantName;
    }

    private void Save()
    {
        SettingsService.Save(new CompanySettings
        {
            CompanyName = _company.Text.Trim(),
            Currency = _currency.Text.Trim(),
            WarningThreshold = ValidationHelper.ToDecimal(_warning.Text),
            CriticalThreshold = ValidationHelper.ToDecimal(_critical.Text),
            ConsultantName = _consultant.Text.Trim()
        });

        UiHelper.Info("Configuración guardada correctamente.");
    }
}