using System.Windows.Forms;
using ZERNYX.CloudControl.Helpers;
using ZERNYX.CloudControl.Services;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class AuditForm : UserControl
{
    private readonly DataGridView _grid = new();
    private readonly Label _summary = new();

    public AuditForm()
    {
        BackColor = AppColors.Background;
        Padding = new Padding(0, 10, 0, 0);

        Panel actions = new()
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = AppColors.Background
        };

        Button regenerateButton = AppTheme.Button("Recalcular auditoría", true);
        regenerateButton.Width = 180;
        regenerateButton.Left = 0;
        regenerateButton.Top = 6;
        regenerateButton.Click += (_, _) => RegenerateAudit();

        Button refreshButton = AppTheme.Button("Refrescar");
        refreshButton.Width = 110;
        refreshButton.Left = 190;
        refreshButton.Top = 6;
        refreshButton.Click += (_, _) => LoadData();

        actions.Controls.Add(regenerateButton);
        actions.Controls.Add(refreshButton);

        _summary.Dock = DockStyle.Top;
        _summary.Height = 42;
        _summary.Font = AppFonts.BodyBold;
        _summary.ForeColor = AppColors.Text;

        ConfigureGrid();

        Controls.Add(_grid);
        Controls.Add(_summary);
        Controls.Add(actions);

        LoadData();
    }

    private void ConfigureGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.BackgroundColor = AppColors.Surface;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.RowHeadersVisible = false;
    }

    private void LoadData()
    {
        _summary.Text =
            $"Ahorro potencial detectado: {MoneyHelper.Format(AuditService.EstimatedSaving())} · " +
            $"Alertas críticas: {AuditService.CriticalCount()}";

        _grid.DataSource = AuditService.List()
            .Select(x => new
            {
                Severidad = x.Severity,
                Hallazgo = x.Title,
                Recurso = x.ResourceName,
                Recomendación = x.Recommendation,
                AhorroEstimado = MoneyHelper.Format(x.EstimatedSaving)
            })
            .ToList();
    }

    private void RegenerateAudit()
    {
        if (!UiHelper.Confirm("¿Recalcular la auditoría usando los recursos actuales?"))
        {
            return;
        }

        AuditService.RegenerateFromResources();
        LoadData();

        UiHelper.Info("Auditoría recalculada correctamente.");
    }
}