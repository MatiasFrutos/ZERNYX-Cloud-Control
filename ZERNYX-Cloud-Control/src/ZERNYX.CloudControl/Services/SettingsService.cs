using Microsoft.Data.Sqlite;
using ZERNYX.CloudControl.Models;

namespace ZERNYX.CloudControl.Services;

public static class SettingsService
{
    public static CompanySettings Get()
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        SELECT company_name, currency, warning_threshold, critical_threshold, consultant_name
        FROM settings
        WHERE id = 1;
        """;

        using SqliteDataReader reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return new CompanySettings();
        }

        return new CompanySettings
        {
            CompanyName = reader.GetString(0),
            Currency = reader.GetString(1),
            WarningThreshold = reader.GetDecimal(2),
            CriticalThreshold = reader.GetDecimal(3),
            ConsultantName = reader.GetString(4)
        };
    }

    public static void Save(CompanySettings settings)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        INSERT INTO settings
        (id, company_name, currency, warning_threshold, critical_threshold, consultant_name)
        VALUES
        (1, $company, $currency, $warning, $critical, $consultant)
        ON CONFLICT(id) DO UPDATE SET
            company_name = excluded.company_name,
            currency = excluded.currency,
            warning_threshold = excluded.warning_threshold,
            critical_threshold = excluded.critical_threshold,
            consultant_name = excluded.consultant_name;
        """;

        command.Parameters.AddWithValue("$company", settings.CompanyName);
        command.Parameters.AddWithValue("$currency", settings.Currency);
        command.Parameters.AddWithValue("$warning", settings.WarningThreshold);
        command.Parameters.AddWithValue("$critical", settings.CriticalThreshold);
        command.Parameters.AddWithValue("$consultant", settings.ConsultantName);

        command.ExecuteNonQuery();
    }
}