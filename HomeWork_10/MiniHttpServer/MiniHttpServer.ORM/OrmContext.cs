using Npgsql;

namespace MiniHttpServer.ORM;

public class OrmContext : IOrmContext
{
    private readonly string connectionString;

    public OrmContext(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(
        string tableName,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var result = new List<T>();

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            SqlGenerator.SelectAll(tableName), connection);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(EntityMapper.Map<T>(reader));
        }

        return result;
    }

    public async Task<int> InsertAsync<T>(
        string tableName,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            SqlGenerator.Insert<T>(tableName), connection);

        AddParameters(command, entity);

        return await command.ExecuteNonQueryAsync(
            cancellationToken);
    }

    public async Task<int> UpdateAsync<T>(
        string tableName,
        int id,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            SqlGenerator.Update<T>(tableName), connection);

        AddParameters(command, entity);

        command.Parameters.AddWithValue("id", id);

        return await command.ExecuteNonQueryAsync(
            cancellationToken);
    }

    public async Task<int> DeleteAsync(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(
            SqlGenerator.Delete(tableName), connection);

        command.Parameters.AddWithValue("id", id);

        return await command.ExecuteNonQueryAsync(
            cancellationToken);
    }

    private static void AddParameters<T>(
        NpgsqlCommand command, T entity)
    {
        foreach (var property in SqlGenerator.GetProperties<T>())
        {
            object? value = property.GetValue(entity);

            var parameter = command.CreateParameter();

            parameter.ParameterName = property.Name;
            parameter.Value = value ?? DBNull.Value;

            if (value == null)
            {
                Type type = Nullable.GetUnderlyingType(
                    property.PropertyType) ?? property.PropertyType;

                parameter.DbType = Type.GetTypeCode(type) switch
                {
                    TypeCode.String => System.Data.DbType.String,
                    TypeCode.Int32 => System.Data.DbType.Int32,
                    TypeCode.Int64 => System.Data.DbType.Int64,
                    TypeCode.Decimal => System.Data.DbType.Decimal,
                    TypeCode.Boolean => System.Data.DbType.Boolean,
                    TypeCode.Double => System.Data.DbType.Double,
                    TypeCode.Single => System.Data.DbType.Single,
                    TypeCode.DateTime => System.Data.DbType.DateTime,
                    _ => throw new NotSupportedException(
                        "Неподдерживаемый тип")
                };
            }

            command.Parameters.Add(parameter);
        }
    }
}
