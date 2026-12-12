namespace StoreAnalytics.Models;

/// <summary>
/// Категория товаров.
/// </summary>
/// <param name="Id">Уникальный идентификатор.</param>
/// <param name="Name">Название категории.</param>
public sealed record Category(int Id, string Name);
