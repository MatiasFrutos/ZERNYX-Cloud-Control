using Microsoft.Data.Sqlite;
using ZERNYX.CloudControl.Models;

namespace ZERNYX.CloudControl.Services;

public static class ResourceService
{
    public static List<CloudResource> List()
    {
        List<CloudResource> items = [];

        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        SELECT id, name, resource_type, region, status, monthly_cost, owner, notes
        FROM resources
        ORDER BY monthly_cost DESC, name ASC;
        """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new CloudResource
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                ResourceType = reader.GetString(2),
                Region = reader.GetString(3),
                Status = reader.GetString(4),
                MonthlyCost = reader.GetDecimal(5),
                Owner = reader.GetString(6),
                Notes = reader.GetString(7)
            });
        }

        return items;
    }

    public static CloudResource? GetById(int id)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        SELECT id, name, resource_type, region, status, monthly_cost, owner, notes
        FROM resources
        WHERE id = $id;
        """;

        command.Parameters.AddWithValue("$id", id);

        using SqliteDataReader reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return new CloudResource
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            ResourceType = reader.GetString(2),
            Region = reader.GetString(3),
            Status = reader.GetString(4),
            MonthlyCost = reader.GetDecimal(5),
            Owner = reader.GetString(6),
            Notes = reader.GetString(7)
        };
    }

    public static void Add(CloudResource resource)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        INSERT INTO resources
        (name, resource_type, region, status, monthly_cost, owner, notes)
        VALUES
        ($name, $type, $region, $status, $cost, $owner, $notes);
        """;

        command.Parameters.AddWithValue("$name", resource.Name);
        command.Parameters.AddWithValue("$type", resource.ResourceType);
        command.Parameters.AddWithValue("$region", resource.Region);
        command.Parameters.AddWithValue("$status", resource.Status);
        command.Parameters.AddWithValue("$cost", resource.MonthlyCost);
        command.Parameters.AddWithValue("$owner", resource.Owner);
        command.Parameters.AddWithValue("$notes", resource.Notes);

        command.ExecuteNonQuery();
    }

    public static void Update(CloudResource resource)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
        """
        UPDATE resources
        SET
            name = $name,
            resource_type = $type,
            region = $region,
            status = $status,
            monthly_cost = $cost,
            owner = $owner,
            notes = $notes
        WHERE id = $id;
        """;

        command.Parameters.AddWithValue("$id", resource.Id);
        command.Parameters.AddWithValue("$name", resource.Name);
        command.Parameters.AddWithValue("$type", resource.ResourceType);
        command.Parameters.AddWithValue("$region", resource.Region);
        command.Parameters.AddWithValue("$status", resource.Status);
        command.Parameters.AddWithValue("$cost", resource.MonthlyCost);
        command.Parameters.AddWithValue("$owner", resource.Owner);
        command.Parameters.AddWithValue("$notes", resource.Notes);

        command.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using SqliteConnection connection = new(DatabaseService.ConnectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM resources WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}