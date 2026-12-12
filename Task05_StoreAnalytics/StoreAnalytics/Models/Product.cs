namespace StoreAnalytics.Models;

/// <summary>
/// Товар интернет-магазина.
/// </summary>
/// <param name="Id">Уникальный идентификатор.</param>
/// <param name="Name">Наименование.</param>
/// <param name="CategoryId">Идентификатор категории.</param>
/// <param name="SupplierId">Идентификатор поставщика; <see langword="null"/>, если поставщик не указан.</param>
/// <param name="Price">Цена в рублях.</param>
/// <param name="StockQuantity">Остаток на складе.</param>
/// <param name="IsActive">Признак активности товара.</param>
/// <param name="CreatedAt">Дата добавления товара.</param>
public sealed record Product(
    int Id,
    string Name,
    int CategoryId,
    int? SupplierId,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);
