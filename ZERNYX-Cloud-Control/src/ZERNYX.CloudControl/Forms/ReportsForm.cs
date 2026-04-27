using System.Windows.Forms;
using ZERNYX.CloudControl.Helpers;
using ZERNYX.CloudControl.Services;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class ReportsForm : UserControl
{
    private readonly TextBox _preview = new();

    public ReportsForm()
    {
        BackColor = AppColors.Background;
        Padding = new Padding(0, 10, 0, 0);

        Panel actions = new()
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = AppColors.Background
        };

        Button generateButton = AppTheme.Button("Actualizar vista", true);
        generateButton.Width = 140;
        generateButton.Left = 0;
        generateButton.Top = 6;
        generateButton.Click += (_, _) => LoadPreview();

        Button saveButton = AppTheme.Button("Guardar TXT");
        saveButton.Width = 120;
        saveButton.Left = 150;
        saveButton.Top = 6;
        saveButton.Click += (_, _) => SaveReport();

        Button exportResourcesButton = AppTheme.Button("Exportar recursos CSV");
        exportResourcesButton.Width = 175;
        exportResourcesButton.Left = 280;
        exportResourcesButton.Top = 6;
        exportResourcesButton.Click += (_, _) => ExportResources();

        Button exportCostsButton = AppTheme.Button("Exportar costos CSV");
        exportCostsButton.Width = 160;
        exportCostsButton.Left = 465;
        exportCostsButton.Top = 6;
        exportCostsButton.Click += (_, _) => ExportCosts();

        actions.Controls.Add(generateButton);
        actions.Controls.Add(saveButton);
        actions.Controls.Add(exportResourcesButton);
        actions.Controls.Add(exportCostsButton);

        _preview.Dock = DockStyle.Fill;
        _preview.Multiline = true;
        _preview.ScrollBars = ScrollBars.Both;
        _preview.Font = new System.Drawing.Font("Consolas", 9.5F);
        _preview.BackColor = AppColors.Surface;
        _preview.ForeColor = AppColors.Text;
        _preview.BorderStyle = BorderStyle.FixedSingle;

        Controls.Add(_preview);
        Controls.Add(actions);

        LoadPreview();
    }

    private void LoadPreview()
    {
        _preview.Text = ReportService.GenerateExecutiveReport();
    }

    private void SaveReport()
    {
        string path = ReportService.SaveExecutiveReport();
        UiHelper.Info($"Reporte guardado correctamente:\n\n{path}");
    }

    private void ExportResources()
    {
        string path = CsvExportService.ExportResources();
        UiHelper.Info($"Recursos exportados correctamente:\n\n{path}");
    }

    private void ExportCosts()
    {
        string path = CsvExportService.ExportCosts();
        UiHelper.Info($"Costos exportados correctamente:\n\n{path}");
    }
}