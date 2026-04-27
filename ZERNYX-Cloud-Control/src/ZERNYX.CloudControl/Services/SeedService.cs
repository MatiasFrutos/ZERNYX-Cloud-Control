using Microsoft.Data.Sqlite;

namespace ZERNYX.CloudControl.Services;

public static class SeedService
{
    public static void EnsureSeedData()
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        if (HasRows(connection, "resources")) return;

        Execute(connection,
        """
        INSERT INTO resources (name, resource_type, region, status, monthly_cost, owner, notes)
        VALUES
        ('VM-ERP-Produccion', 'Virtual Machine', 'Brazil South', 'Activa', 186.50, 'Sistemas', 'Servidor principal de ERP'),
        ('Storage-Backups', 'Storage Account', 'Brazil South', 'Activa', 42.20, 'Infraestructura', 'Backups mensuales'),
        ('SQL-Clientes', 'Azure SQL', 'East US', 'Activa', 122.90, 'Administracion', 'Base de clientes'),
        ('App-Web-Intranet', 'App Service', 'Brazil South', 'Activa', 35.40, 'Desarrollo', 'Portal interno'),
        ('VM-Test-Legacy', 'Virtual Machine', 'East US', 'Sin uso', 94.00, 'Sistemas', 'Ambiente viejo sin apagar');
        """);

        Execute(connection,
        """
        INSERT INTO costs (month, service_name, category, amount, currency, notes)
        VALUES
        ('2026-04', 'VM-ERP-Produccion', 'Compute', 186.50, 'USD', 'Costo estimado mensual'),
        ('2026-04', 'Storage-Backups', 'Storage', 42.20, 'USD', 'Costo estimado mensual'),
        ('2026-04', 'SQL-Clientes', 'Database', 122.90, 'USD', 'Costo estimado mensual'),
        ('2026-04', 'App-Web-Intranet', 'App Service', 35.40, 'USD', 'Costo estimado mensual'),
        ('2026-04', 'VM-Test-Legacy', 'Compute', 94.00, 'USD', 'Revisar posible baja');
        """);

        Execute(connection,
        """
        INSERT INTO audit_findings (severity, title, resource_name, recommendation, estimated_saving)
        VALUES
        ('Crítico', 'VM sin uso detectada', 'VM-Test-Legacy', 'Apagar o eliminar si no tiene uso productivo.', 94.00),
        ('Medio', 'Storage sin política de ciclo de vida', 'Storage-Backups', 'Configurar lifecycle management para mover datos fríos.', 12.00),
        ('Bajo', 'App Service sin etiquetas', 'App-Web-Intranet', 'Agregar tags de área, responsable y criticidad.', 0.00);
        """);

        Execute(connection,
        """
        INSERT OR IGNORE INTO settings
        (id, company_name, currency, warning_threshold, critical_threshold, consultant_name)
        VALUES
        (1, 'Cliente PyME', 'USD', 150, 300, 'ZERNYX');
        """);
    }

    private static bool HasRows(SqliteConnection connection, string table)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {table}";
        long count = (long)(command.ExecuteScalar() ?? 0);
        return count > 0;
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}