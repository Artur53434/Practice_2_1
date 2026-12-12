namespace CrudDatabase.Domain;

/// <summary>
/// Репозиторий товаров. Реализации могут использовать ADO.NET или Entity Framework.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Возвращает все товары, отсортированные по идентификатору.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список товаров.</returns>
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает товар по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Найденный товар или <see langword="null"/>.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет товар и возвращает назначенный идентификатор.
    /// </summary>
    /// <param name="product">Добавляемый товар.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    Task<int> CreateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующий товар.
    /// </summary>
    /// <param name="product">Товар с новыми значениями.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><see langword="true"/>, если запись обновлена.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет товар.
    /// </summary>
    /// <param name="id">Идентификатор товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><see langword="true"/>, если запись удалена.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
