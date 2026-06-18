using DynamicConfig.Core.Abstractions;
using DynamicConfig.Core.Models;
using Npgsql;

namespace DynamicConfig.Core.Storage;

public sealed class PostgresConfigurationRepository : IConfigurationRepository
{
    private readonly string _connectionString;

    public PostgresConfigurationRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<ConfigurationItem>> GetActiveByApplicationAsync(
        string applicationName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationName);

        const string sql = """
            SELECT id, name, type, value, is_active, application_name, updated_at
            FROM configuration_items
            WHERE application_name = @application_name
              AND is_active = TRUE
            ORDER BY id;
            """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("application_name", applicationName);

        var items = new List<ConfigurationItem>();

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            items.Add(new ConfigurationItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Type = reader.GetString(2),
                Value = reader.GetString(3),
                IsActive = reader.GetBoolean(4),
                ApplicationName = reader.GetString(5),
                UpdatedAt = reader.GetDateTime(6)
            });
        }

        return items;
    }
}
