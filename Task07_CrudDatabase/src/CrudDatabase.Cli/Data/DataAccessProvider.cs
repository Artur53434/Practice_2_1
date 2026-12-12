namespace CrudDatabase.Cli.Data;

/// <summary>
/// Провайдер доступа к данным.
/// </summary>
public enum DataAccessProvider
{
    /// <summary>Прямые запросы через ADO.NET.</summary>
    AdoNet,

    /// <summary>Запросы через Entity Framework Core.</summary>
    EntityFramework,
}
