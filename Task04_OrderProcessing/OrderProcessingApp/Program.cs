using System.Globalization;
using System.Text;
using OrderProcessingApp.Delegates;
using OrderProcessingApp.Models;
using OrderProcessingApp.Services;
using OrderProcessingApp.Subscribers;

namespace OrderProcessingApp;

/// <summary>
/// Демонстрация делегатов, замыканий, событий и обработки ошибок в цепочке подписчиков.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        var processor = new OrderProcessor(message => Console.Error.WriteLine($"[notification] {message}"));
        var consoleNotifier = new ConsoleOrderNotifier("console");
        var emailNotifier = new EmailNotifier("client@example.com");
        var auditTrail = new OrderAuditTrail();

        // Порядок подписки важен: «сломанный» обработчик стоит в середине цепочки.
        processor.OrderProcessed += consoleNotifier.OnOrderProcessed;
        processor.OrderProcessed += (_, _) =>
            throw new InvalidOperationException("Имитация сбоя внешнего уведомления.");
        processor.OrderProcessed += emailNotifier.OnOrderProcessed;
        processor.OrderProcessed += auditTrail.OnOrderProcessed;

        // Action<string> — мультикаст-делегат: сообщение получают консоль и накопитель.
        var logMessages = new List<string>();
        string logPrefix = "order";
        Action<string> log = message => Console.WriteLine($"[{logPrefix}] {message}");
        log += logMessages.Add;

        decimal discountPercent = 10m;
        Func<decimal, decimal> roundPrice = static price =>
            decimal.Round(price, 2, MidpointRounding.AwayFromZero);
        Func<decimal, decimal> transformPrice = price =>
            roundPrice(price * (1m - discountPercent / 100m));

        Predicate<OrderItem> shouldProcess = static item => item.Price > 0m;
        ItemTotalCalculator calculateItemTotal = CalculateItemTotal;

        Console.WriteLine("=== Заказ №1: скидка 10 % ===");
        Console.WriteLine($"Подписчиков журнала: {log.GetInvocationList().Length}.");
        decimal firstTotal = processor.Process(
            orderId: 1,
            items:
            [
                new OrderItem("Ноутбук", 75_000m, 1),
                new OrderItem("Мышь", 2_500m, 2),
                new OrderItem("Подарочная упаковка", 0m, 1),
                new OrderItem("Кабель USB-C", 1_200m, 3),
            ],
            shouldProcess,
            transformPrice,
            calculateItemTotal,
            log);

        Console.WriteLine();
        Console.WriteLine($"Итог заказа №1: {firstTotal:N2} ₽.");
        Console.WriteLine($"Записей в журнале: {logMessages.Count}.");
        Console.WriteLine();

        // Замыкание захватывает переменную, а не её значение:
        // тот же делегат transformPrice теперь применяет скидку 20 %.
        discountPercent = 20m;

        // Демонстрация отписки: аудит больше не получает уведомления.
        processor.OrderProcessed -= auditTrail.OnOrderProcessed;

        Console.WriteLine("=== Заказ №2: скидка 20 %, аудит отписан ===");
        decimal secondTotal = processor.Process(
            orderId: 2,
            items:
            [
                new OrderItem("Монитор", 30_000m, 1),
                new OrderItem("Клавиатура", 5_000m, 1),
            ],
            shouldProcess,
            transformPrice,
            calculateItemTotal,
            log);

        Console.WriteLine();
        Console.WriteLine($"Итог заказа №2: {secondTotal:N2} ₽.");
        Console.WriteLine($"Записей в аудите: {auditTrail.Entries.Count}.");
        foreach (string entry in auditTrail.Entries)
        {
            Console.WriteLine($"  {entry}");
        }
    }

    private static decimal CalculateItemTotal(OrderItem item, decimal transformedUnitPrice) =>
        transformedUnitPrice * item.Quantity;
}
