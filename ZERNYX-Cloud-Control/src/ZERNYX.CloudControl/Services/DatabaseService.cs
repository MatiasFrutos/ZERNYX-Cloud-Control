using Microsoft.Data.Sqlite;
using ZERNYX.CloudControl.Helpers;

namespace ZERNYX.CloudControl.Services;

public static class DatabaseService
{
    public static string DatabasePath => Path.Combine(FileHelper.AppDataFolder(), "cloud-control.db");

    public static string ConnectionString => $"Data Source={DatabasePath}";

    public static void Initialize()
    {
        using SqliteConnection connection = new(ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();

        command.CommandText =
        """
        CREATE TABLE IF NOT EXISTS resources (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT NOT NULL,
            resource_type TEXT NOT NULL,
            region TEXT NOT NULL,
            status TEXT NOT NULL,
            monthly_cost REAL NOT NULL DEFAULT 0,
            owner TEXT NOT NULL DEFAULT '',
            notes TEXT NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS costs (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            month TEXT NOT NULL,
            service_name TEXT NOT NULL,
            category TEXT NOT NULL,
            amount REAL NOT NULL DEFAULT 0,
            currency TEXT NOT NULL DEFAULT 'USD',
            notes TEXT NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS audit_findings (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            severity TEXT NOT NULL,
            title TEXT NOT NULL,
            resource_name TEXT NOT NULL,
            recommendation TEXT NOT NULL,
            estimated_saving REAL NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS settings (
            id INTEGER PRIMARY KEY CHECK (id = 1),
            company_name TEXT NOT NULL,
            currency TEXT NOT NULL,
            warning_threshold REAL NOT NULL,
            critical_threshold REAL NOT NULL,
            consultant_name TEXT NOT NULL
        );
        """;

        command.ExecuteNonQuery();
    }
}