using System.Data;
using System.Globalization;
using CrudDatabase.Domain;
using Microsoft.Data.SqlClient;

namespace CrudDatabase.AdoNet;

/// <summary>
/// Репозиторий товаров на ADO.NET с параметризованными SQL-запросами.
/// </summary>
public sealed class AdoNetProductRepository : IProductRepository
{
    private const string SelectColumns = "Id, Name, Price, StockQuantity";

    private readonly string _connectionString;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных.</param>
    public AdoNetProductRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = $"SELECT {SelectColumns} FROM dbo.Products ORDER BY Id;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        var products = new List<Product>();
        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(Map(reader));
        }

        return products;
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = $"SELECT {SelectColumns} FROM dbo.Products WHERE Id = @Id;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        product.Validate();

        const string sql = """
            INSERT INTO dbo.Products (Name, Price, StockQuantity)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Price, @StockQuantity);
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, product);

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null
            ? throw new InvalidOperationException("База данных не вернула идентификатор созданного товара.")
            : Convert.ToInt32(result, CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        product.Validate();

        const string sql = """
            UPDATE dbo.Products
            SET Name = @Name,
                Price = @Price,
                StockQuantity = @StockQuantity
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, product);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;

        int affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbo.Products WHERE Id = @Id;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        int affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);
        return affectedRows > 0;
    }

    private static void AddParameters(SqlCommand command, Product product)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, Product.NameMaxLength).Value = product.Name;

        SqlParameter priceParameter = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParameter.Precision = 18;
        priceParameter.Scale = 2;
        priceParameter.Value = product.Price;

        command.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = product.StockQuantity;
    }

    private static Product Map(SqlDataReader reader) =>
        new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Price = reader.GetDecimal(2),
            StockQuantity = reader.GetInt32(3),
        };
}
