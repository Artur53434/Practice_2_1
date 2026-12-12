using OrderProcessingApp.Models;

namespace OrderProcessingApp.Subscribers;

/// <summary>
/// Выводит уведомление о готовом заказе в консоль.
/// </summary>
public sealed class ConsoleOrderNotifier
{
    private readonly string _channelName;

    /// <summary>
    /// Создаёт уведомитель.
    /// </summary>
    /// <param name="channelName">Название канала уведомлений.</param>
    public ConsoleOrderNotifier(string channelName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channelName);
        _channelName = channelName;
    }

    /// <summary>
    /// Обрабатывает событие завершения заказа.
    /// </summary>
    /// <param name="sender">Источник события.</param>
    /// <param name="e">Данные обработанного заказа.</param>
    public void OnOrderProcessed(object? sender, OrderProcessedEventArgs e)
    {
        Console.WriteLine(
            $"[{_channelName}] Заказ #{e.OrderId} обработан: {e.Total:N2} ₽, " +
            $"позиций — {e.ProcessedItemsCount}, время — {e.ProcessedAt:HH:mm:ss}.");
    }
}
