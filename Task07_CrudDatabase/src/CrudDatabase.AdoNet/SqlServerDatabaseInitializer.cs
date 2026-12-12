using System.Data;
using Microsoft.Data.SqlClient;

namespace CrudDatabase.AdoNet;

/// <summary>
/// Создаёт базу данных и схему, если они ещё не существуют.
/// Работает через ADO.NET и не зависит от выбранного репозитория.
/// </summary>
public sealed class SqlServerDatabaseInitializer
{
    private readonly string _connectionString;
    private readonly string _databaseName;

    /// <summary>
    /// Создаёт инициализатор.
    /// </summary>
    /// <param name="connectionString">Строка подключения с именем базы данных.</param>
    /// <exception cref="ArgumentException">Строка подключения пуста или не содержит имя базы данных.</exception>
    public SqlServerDatabaseInitializer(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        var builder = new SqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
        {
            throw new ArgumentException(
                "Строка подключения должна содержать имя базы данных (Initial Catalog/Database).",
                nameof(connectionString));
        }

        _connectionString = connectionString;
        _databaseName = builder.InitialCatalog;
    }

    /// <summary>Имя базы данных из строки подключения.</summary>
    public string DatabaseName => _databaseName;

    /// <summary>
    /// Создаёт базу данных и таблицу <c>dbo.Products</c>, если их нет.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
        await EnsureSchemaAsync(cancellationToken);
    }

    private async Task EnsureDatabaseAsync(CancellationToken cancellationToken)
    {
        var masterBuilder = new SqlConnectionStringBuilder(_connectionString)
        {
            InitialCatalog = "master",
        };

        await using var connection = new SqlConnection(masterBuilder.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using (SqlCommand existsCommand = connection.CreateCommand())
        {
            existsCommand.CommandText = "SELECT DB_ID(@databaseName);";
            existsCommand.Parameters.Add("@databaseName", SqlDbType.NVarChar, 128).Value = _databaseName;

            object? result = await existsCommand.ExecuteScalarAsync(cancellationToken);
            if (result is not null and not DBNull)
            {
                return;
            }
        }

        await using SqlCommand createCommand = connection.CreateCommand();
        createCommand.CommandText = $"CREATE DATABASE {QuoteIdentifier(_databaseName)};";
        await createCommand.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        const string schemaSql = """
            IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Products
                (
                    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
                    Name NVARCHAR(200) NOT NULL,
                    Price DECIMAL(18,2) NOT NULL,
                    StockQuantity INT NOT NULL,
                    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
                    CONSTRAINT CK_Products_StockQuantity CHECK (StockQuantity >= 0)
                );
            END;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = schemaSql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string QuoteIdentifier(string identifier) =>
        $"[{identifier.Replace("]", "]]", StringComparison.Ordinal)}]";
}
