using System.Text;
using ZERNYX.CloudControl.Helpers;

namespace ZERNYX.CloudControl.Services;

public static class ReportService
{
    public static string GenerateExecutiveReport()
    {
        var resources = ResourceService.List();
        var costs = CostService.List();
        var findings = AuditService.List();

        StringBuilder sb = new();

        sb.AppendLine("============================================================");
        sb.AppendLine(" ZERNYX CLOUD CONTROL · REPORTE EJECUTIVO");
        sb.AppendLine(" Azure Cost Watcher para pymes");
        sb.AppendLine("============================================================");
        sb.AppendLine();
        sb.AppendLine($"Fecha de generación: {DateHelper.FriendlyDate(DateTime.Now)}");
        sb.AppendLine();

        sb.AppendLine("RESUMEN GENERAL");
        sb.AppendLine("------------------------------------------------------------");
        sb.AppendLine($"Recursos registrados: {resources.Count}");
        sb.AppendLine($"Costo mensual estimado: {MoneyHelper.Format(costs.Sum(x => x.Amount))}");
        sb.AppendLine($"Alertas críticas: {findings.Count(x => x.Severity == "Crítico")}");
        sb.AppendLine($"Ahorro potencial: {MoneyHelper.Format(findings.Sum(x => x.EstimatedSaving))}");
        sb.AppendLine();

        sb.AppendLine("RECURSOS CLOUD");
        sb.AppendLine("------------------------------------------------------------");

        foreach (var item in resources)
        {
            sb.AppendLine($"- {item.Name} | {item.ResourceType} | {item.Status} | {MoneyHelper.Format(item.MonthlyCost)}");
        }

        sb.AppendLine();
        sb.AppendLine("HALLAZGOS DE AUDITORÍA");
        sb.AppendLine("------------------------------------------------------------");

        foreach (var item in findings)
        {
            sb.AppendLine($"- [{item.Severity}] {item.Title}");
            sb.AppendLine($"  Recurso: {item.ResourceName}");
            sb.AppendLine($"  Recomendación: {item.Recommendation}");
            sb.AppendLine($"  Ahorro estimado: {MoneyHelper.Format(item.EstimatedSaving)}");
            sb.AppendLine();
        }

        sb.AppendLine("============================================================");
        sb.AppendLine(" Desarrollo realizado por Matias Frutos · ZERNYX");
        sb.AppendLine("============================================================");

        return sb.ToString();
    }

    public static string SaveExecutiveReport()
    {
        string report = GenerateExecutiveReport();
        string fileName = $"zernyx-cloud-report-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
        string path = Path.Combine(FileHelper.ReportsFolder(), fileName);

        File.WriteAllText(path, report, Encoding.UTF8);

        return path;
    }
}