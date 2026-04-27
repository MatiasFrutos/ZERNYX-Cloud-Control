using System.Text;
using ZERNYX.CloudControl.Helpers;

namespace ZERNYX.CloudControl.Services;

public static class CsvExportService
{
    public static string ExportResources()
    {
        var resources = ResourceService.List();

        string fileName = $"zernyx-cloud-resources-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
        string path = Path.Combine(FileHelper.ReportsFolder(), fileName);

        StringBuilder sb = new();

        sb.AppendLine("Id,Nombre,Tipo,Region,Estado,CostoMensual,Responsable,Notas");

        foreach (var item in resources)
        {
            sb.AppendLine(string.Join(",",
                Escape(item.Id.ToString()),
                Escape(item.Name),
                Escape(item.ResourceType),
                Escape(item.Region),
                Escape(item.Status),
                Escape(item.MonthlyCost.ToString("0.00")),
                Escape(item.Owner),
                Escape(item.Notes)
            ));
        }

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        return path;
    }

    public static string ExportCosts()
    {
        var costs = CostService.List();

        string fileName = $"zernyx-cloud-costs-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
        string path = Path.Combine(FileHelper.ReportsFolder(), fileName);

        StringBuilder sb = new();

        sb.AppendLine("Id,Mes,Servicio,Categoria,Monto,Moneda,Notas");

        foreach (var item in costs)
        {
            sb.AppendLine(string.Join(",",
                Escape(item.Id.ToString()),
                Escape(item.Month),
                Escape(item.ServiceName),
                Escape(item.Category),
                Escape(item.Amount.ToString("0.00")),
                Escape(item.Currency),
                Escape(item.Notes)
            ));
        }

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        return path;
    }

    private static string Escape(string? value)
    {
        string safe = value ?? "";

        if (safe.Contains(',') || safe.Contains('"') || safe.Contains('\n') || safe.Contains('\r'))
        {
            safe = safe.Replace("\"", "\"\"");
            return $"\"{safe}\"";
        }

        return safe;
    }
}