using OrderProcessingApp.Models;

namespace OrderProcessingApp.Subscribers;

/// <summary>
/// Имитация отправки письма клиенту. Никаких реальных сетевых вызовов не выполняет.
/// </summary>
public sealed class EmailNotifier
{
    private readonly string _email;

    /// <summary>
    /// Создаёт уведомитель по электронной почте.
    /// </summary>
    /// <param name="email">Адрес получателя.</param>
    public EmailNotifier(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        _email = email;
    }

    /// <summary>
    /// Обрабатывает событие завершения заказа.
    /// </summary>
    /// <param name="sender">Источник события.</param>
    /// <param name="e">Данные обработанного заказа.</param>
    public void OnOrderProcessed(object? sender, OrderProcessedEventArgs e)
    {
        Console.WriteLine($"[email] Письмо на {_email}: заказ #{e.OrderId} на сумму {e.Total:N2} ₽.");
    }
}
