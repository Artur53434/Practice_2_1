namespace CrudDatabase.Cli.Configuration;

/// <summary>
/// Настройки приложения, считанные из appsettings.json.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Строки подключения.</summary>
    public ConnectionStringsSettings ConnectionStrings { get; init; } = new();

    /// <summary>Настройки доступа к данным.</summary>
    public DataAccessSettings DataAccess { get; init; } = new();
}

/// <summary>
/// Строки подключения приложения.
/// </summary>
public sealed class ConnectionStringsSettings
{
    /// <summary>Строка подключения к базе данных утилиты.</summary>
    public string CrudDatabase { get; init; } = string.Empty;
}

/// <summary>
/// Настройки выбора провайдера доступа к данным.
/// </summary>
public sealed class DataAccessSettings
{
    /// <summary>Имя провайдера: <c>AdoNet</c> или <c>EntityFramework</c>.</summary>
    public string Provider { get; init; } = "AdoNet";
}
