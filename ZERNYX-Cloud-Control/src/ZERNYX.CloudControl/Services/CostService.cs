using Microsoft.Data.Sqlite;
using ZERNYX.CloudControl.Models;

namespace ZERNYX.CloudControl.Services;

public static class CostService
{
    public static List<CostEntry> List()
    {
        List<CostEntry> items = [];

        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        SELECT id, month, service_name, category, amount, currency, notes
        FROM costs
        ORDER BY month DESC, amount DESC;
        """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new CostEntry
            {
                Id = reader.GetInt32(0),
                Month = reader.GetString(1),
                ServiceName = reader.GetString(2),
                Category = reader.GetString(3),
                Amount = reader.GetDecimal(4),
                Currency = reader.GetString(5),
                Notes = reader.GetString(6)
            });
        }

        return items;
    }

    public static void Add(CostEntry cost)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        INSERT INTO costs
        (month, service_name, category, amount, currency, notes)
        VALUES
        ($month, $service, $category, $amount, $currency, $notes);
        """;

        command.Parameters.AddWithValue("$month", cost.Month);
        command.Parameters.AddWithValue("$service", cost.ServiceName);
        command.Parameters.AddWithValue("$category", cost.Category);
        command.Parameters.AddWithValue("$amount", cost.Amount);
        command.Parameters.AddWithValue("$currency", cost.Currency);
        command.Parameters.AddWithValue("$notes", cost.Notes);

        command.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM costs WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public static decimal TotalMonthlyCost()
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT IFNULL(SUM(amount), 0) FROM costs";

        return Convert.ToDecimal(command.ExecuteScalar());
    }
}