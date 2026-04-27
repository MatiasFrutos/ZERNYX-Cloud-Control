using Microsoft.Data.Sqlite;
using ZERNYX.CloudControl.Models;

namespace ZERNYX.CloudControl.Services;

public static class AuditService
{
    public static List<AuditFinding> List()
    {
        List<AuditFinding> items = [];

        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        SELECT id, severity, title, resource_name, recommendation, estimated_saving
        FROM audit_findings
        ORDER BY
            CASE severity
                WHEN 'Crítico' THEN 1
                WHEN 'Medio' THEN 2
                ELSE 3
            END,
            estimated_saving DESC;
        """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new AuditFinding
            {
                Id = reader.GetInt32(0),
                Severity = reader.GetString(1),
                Title = reader.GetString(2),
                ResourceName = reader.GetString(3),
                Recommendation = reader.GetString(4),
                EstimatedSaving = reader.GetDecimal(5)
            });
        }

        return items;
    }

    public static void RegenerateFromResources()
    {
        var resources = ResourceService.List();
        var settings = SettingsService.Get();

        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        Execute(connection, "DELETE FROM audit_findings;");

        foreach (var resource in resources)
        {
            if (resource.Status.Equals("Sin uso", StringComparison.OrdinalIgnoreCase) ||
                resource.Status.Equals("Inactivo", StringComparison.OrdinalIgnoreCase) ||
                resource.Status.Equals("Apagada", StringComparison.OrdinalIgnoreCase))
            {
                InsertFinding(
                    connection,
                    "Crítico",
                    "Recurso sin uso detectado",
                    resource.Name,
                    "Validar si el recurso sigue siendo necesario. Si no tiene dueño funcional ni uso productivo, apagarlo o eliminarlo.",
                    resource.MonthlyCost
                );
            }

            if (resource.MonthlyCost >= settings.CriticalThreshold)
            {
                InsertFinding(
                    connection,
                    "Crítico",
                    "Costo mensual sobre umbral crítico",
                    resource.Name,
                    $"El recurso supera el umbral crítico configurado de {settings.Currency} {settings.CriticalThreshold:0.00}. Revisar tamaño, plan, reserva o apagado programado.",
                    resource.MonthlyCost * 0.25m
                );
            }
            else if (resource.MonthlyCost >= settings.WarningThreshold)
            {
                InsertFinding(
                    connection,
                    "Medio",
                    "Costo mensual sobre umbral de advertencia",
                    resource.Name,
                    $"El recurso supera el umbral de advertencia configurado de {settings.Currency} {settings.WarningThreshold:0.00}. Evaluar optimización.",
                    resource.MonthlyCost * 0.15m
                );
            }

            if (string.IsNullOrWhiteSpace(resource.Owner))
            {
                InsertFinding(
                    connection,
                    "Medio",
                    "Recurso sin responsable asignado",
                    resource.Name,
                    "Asignar responsable interno para trazabilidad, soporte y control presupuestario.",
                    0
                );
            }

            if (string.IsNullOrWhiteSpace(resource.Notes))
            {
                InsertFinding(
                    connection,
                    "Bajo",
                    "Recurso sin documentación operativa",
                    resource.Name,
                    "Agregar notas sobre finalidad, área usuaria, criticidad y contacto responsable.",
                    0
                );
            }
        }
    }

    public static decimal EstimatedSaving()
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT IFNULL(SUM(estimated_saving), 0) FROM audit_findings";

        return Convert.ToDecimal(command.ExecuteScalar());
    }

    public static int CriticalCount()
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM audit_findings WHERE severity = 'Crítico'";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void InsertFinding(
        SqliteConnection connection,
        string severity,
        string title,
        string resourceName,
        string recommendation,
        decimal estimatedSaving)
    {
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText =
        """
        INSERT INTO audit_findings
        (severity, title, resource_name, recommendation, estimated_saving)
        VALUES
        ($severity, $title, $resource, $recommendation, $saving);
        """;

        command.Parameters.AddWithValue("$severity", severity);
        command.Parameters.AddWithValue("$title", title);
        command.Parameters.AddWithValue("$resource", resourceName);
        command.Parameters.AddWithValue("$recommendation", recommendation);
        command.Parameters.AddWithValue("$saving", estimatedSaving);

        command.ExecuteNonQuery();
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}