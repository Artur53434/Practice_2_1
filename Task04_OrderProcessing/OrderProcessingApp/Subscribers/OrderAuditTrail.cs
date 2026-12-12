using OrderProcessingApp.Models;

namespace OrderProcessingApp.Subscribers;

/// <summary>
/// Накапливает аудит обработанных заказов в памяти.
/// </summary>
public sealed class OrderAuditTrail
{
    private readonly List<string> _entries = [];

    /// <summary>Записи аудита в порядке поступления.</summary>
    public IReadOnlyList<string> Entries => _entries;

    /// <summary>
    /// Обрабатывает событие завершения заказа.
    /// </summary>
    /// <param name="sender">Источник события.</param>
    /// <param name="e">Данные обработанного заказа.</param>
    public void OnOrderProcessed(object? sender, OrderProcessedEventArgs e)
    {
        _entries.Add($"Заказ #{e.OrderId}: {e.Total:N2} ₽, {e.ProcessedItemsCount} поз.");
    }
}
