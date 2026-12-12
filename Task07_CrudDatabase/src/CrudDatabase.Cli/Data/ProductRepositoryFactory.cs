using CrudDatabase.AdoNet;
using CrudDatabase.Domain;
using CrudDatabase.EntityFramework;

namespace CrudDatabase.Cli.Data;

/// <summary>
/// Создаёт реализацию репозитория по выбранному провайдеру.
/// </summary>
public static class ProductRepositoryFactory
{
    /// <summary>
    /// Разбирает имя провайдера без учёта регистра.
    /// </summary>
    /// <param name="providerName">Имя провайдера из конфигурации или аргументов командной строки.</param>
    /// <returns>Выбранный провайдер.</returns>
    /// <exception cref="ArgumentException">Имя провайдера неизвестно.</exception>
    public static DataAccessProvider ParseProvider(string providerName)
    {
        if (Enum.TryParse(providerName, ignoreCase: true, out DataAccessProvider provider)
            && Enum.IsDefined(provider))
        {
            return provider;
        }

        throw new ArgumentException(
            $"Неизвестный провайдер «{providerName}». Допустимые значения: AdoNet, EntityFramework.",
            nameof(providerName));
    }

    /// <summary>
    /// Создаёт репозиторий товаров.
    /// </summary>
    /// <param name="provider">Провайдер доступа к данным.</param>
    /// <param name="connectionString">Строка подключения.</param>
    /// <returns>Реализация <see cref="IProductRepository"/>.</returns>
    public static IProductRepository Create(DataAccessProvider provider, string connectionString) =>
        provider switch
        {
            DataAccessProvider.AdoNet => new AdoNetProductRepository(connectionString),
            DataAccessProvider.EntityFramework => EfProductRepository.Create(connectionString),
            _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, "Неизвестный провайдер."),
        };
}
