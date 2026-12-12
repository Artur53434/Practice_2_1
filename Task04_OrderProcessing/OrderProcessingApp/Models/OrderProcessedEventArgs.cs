namespace OrderProcessingApp.Models;

/// <summary>
/// Данные о завершённой обработке заказа.
/// </summary>
public sealed class OrderProcessedEventArgs : EventArgs
{
    /// <summary>
    /// Создаёт аргументы события <c>OrderProcessed</c>.
    /// </summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="total">Итоговая стоимость заказа.</param>
    /// <param name="processedItemsCount">Количество обработанных позиций.</param>
    /// <param name="processedAt">Момент завершения обработки.</param>
    public OrderProcessedEventArgs(
        int orderId,
        decimal total,
        int processedItemsCount,
        DateTimeOffset processedAt)
    {
        OrderId = orderId;
        Total = total;
        ProcessedItemsCount = processedItemsCount;
        ProcessedAt = processedAt;
    }

    /// <summary>Идентификатор заказа.</summary>
    public int OrderId { get; }

    /// <summary>Итоговая стоимость заказа.</summary>
    public decimal Total { get; }

    /// <summary>Количество обработанных позиций.</summary>
    public int ProcessedItemsCount { get; }

    /// <summary>Момент завершения обработки.</summary>
    public DateTimeOffset ProcessedAt { get; }
}
