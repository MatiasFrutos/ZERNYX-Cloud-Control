using System.Windows.Forms;
using ZERNYX.CloudControl.Controls;
using ZERNYX.CloudControl.Helpers;
using ZERNYX.CloudControl.Services;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class DashboardForm : UserControl
{
    public DashboardForm()
    {
        BackColor = AppColors.Background;
        Padding = new Padding(0, 10, 0, 0);

        FlowLayoutPanel statsPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 152,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = false,
            BackColor = AppColors.Background,
            Padding = new Padding(0, 0, 0, 12)
        };

        var resources = ResourceService.List();
        var findings = AuditService.List();
        decimal monthlyCost = CostService.TotalMonthlyCost();
        decimal saving = AuditService.EstimatedSaving();

        StatCard totalResources = new();
        totalResources.SetData(
            "Recursos cloud",
            resources.Count.ToString(),
            "Servicios registrados en Azure"
        );

        StatCard activeResources = new();
        activeResources.SetData(
            "Activos",
            resources.Count(x => x.Status == "Activa").ToString(),
            "Recursos operativos"
        );

        StatCard cost = new();
        cost.SetData(
            "Costo mensual",
            MoneyHelper.Format(monthlyCost),
            "Consumo estimado"
        );

        StatCard alerts = new();
        alerts.SetData(
            "Alertas críticas",
            findings.Count(x => x.Severity == "Crítico").ToString(),
            "Riesgo operativo/costo"
        );

        StatCard savings = new();
        savings.SetData(
            "Ahorro potencial",
            MoneyHelper.Format(saving),
            "Optimización mensual posible"
        );

        statsPanel.Controls.Add(totalResources);
        statsPanel.Controls.Add(activeResources);
        statsPanel.Controls.Add(cost);
        statsPanel.Controls.Add(alerts);
        statsPanel.Controls.Add(savings);

        Panel body = new()
        {
            Dock = DockStyle.Fill,
            BackColor = AppColors.Background
        };

        SplitContainer split = new()
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 590,
            BackColor = AppColors.Background
        };

        split.Panel1.Controls.Add(BuildResourceTable());
        split.Panel2.Controls.Add(BuildAlertPanel());

        body.Controls.Add(split);

        Controls.Add(body);
        Controls.Add(statsPanel);
    }

    private Control BuildResourceTable()
    {
        DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            BackgroundColor = AppColors.Surface,
            BorderStyle = BorderStyle.None,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false
        };

        grid.DataSource = ResourceService.List()
            .Select(x => new
            {
                x.Name,
                Tipo = x.ResourceType,
                x.Region,
                Estado = x.Status,
                Costo = MoneyHelper.Format(x.MonthlyCost),
                Responsable = x.Owner
            })
            .ToList();

        return grid;
    }

    private Control BuildAlertPanel()
    {
        Panel panel = new()
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = AppColors.Background,
            Padding = new Padding(12, 0, 0, 0)
        };

        Label title = new()
        {
            Text = "Alertas de auditoría",
            Dock = DockStyle.Top,
            Height = 34,
            Font = AppFonts.BodyBold,
            ForeColor = AppColors.Text
        };

        panel.Controls.Add(title);

        foreach (var item in AuditService.List().AsEnumerable().Reverse())
        {
            panel.Controls.Add(new AlertCard(
                item.Severity,
                item.Title,
                item.ResourceName,
                item.Recommendation
            ));
        }

        return panel;
    }
}