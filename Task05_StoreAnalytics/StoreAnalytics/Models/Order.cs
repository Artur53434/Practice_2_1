namespace StoreAnalytics.Models;

/// <summary>
/// Заказ покупателя.
/// </summary>
/// <param name="Id">Уникальный идентификатор заказа.</param>
/// <param name="CustomerId">Идентификатор покупателя.</param>
/// <param name="CreatedAt">Дата оформления заказа.</param>
/// <param name="Items">Строки заказа.</param>
public sealed record Order(
    int Id,
    int CustomerId,
    DateTime CreatedAt,
    IReadOnlyList<OrderItem> Items);
