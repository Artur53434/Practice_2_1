using OrderProcessingApp.Delegates;
using OrderProcessingApp.Models;

namespace OrderProcessingApp.Services;

/// <summary>
/// Обрабатывает заказы: фильтрует позиции, преобразует цены, считает итог
/// и уведомляет подписчиков события <see cref="OrderProcessed"/>.
/// </summary>
public sealed class OrderProcessor
{
    private readonly Action<string>? _notificationErrorLog;

    /// <summary>
    /// Создаёт обработчик заказов.
    /// </summary>
    /// <param name="notificationErrorLog">
    /// Необязательный журнал ошибок обработчиков события. Если не задан,
    /// сообщения выводятся в <see cref="Console.Error"/>.
    /// </param>
    public OrderProcessor(Action<string>? notificationErrorLog = null)
    {
        _notificationErrorLog = notificationErrorLog;
    }

    /// <summary>
    /// Возникает после успешной обработки заказа.
    /// </summary>
    public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

    /// <summary>
    /// Обрабатывает заказ и возвращает его итоговую стоимость.
    /// </summary>
    /// <param name="orderId">Положительный идентификатор заказа.</param>
    /// <param name="items">Позиции заказа.</param>
    /// <param name="shouldProcess">Предикат, определяющий, включать ли позицию в расчёт.</param>
    /// <param name="transformPrice">Преобразование цены единицы товара (скидка, налог и т. п.).</param>
    /// <param name="calculateItemTotal">Расчёт стоимости одной позиции.</param>
    /// <param name="log">Необязательный журнал этапов обработки.</param>
    /// <returns>Итоговая стоимость заказа.</returns>
    /// <exception cref="ArgumentNullException">Обязательный аргумент равен <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Идентификатор заказа не положителен.</exception>
    /// <exception cref="ArgumentException">Позиция содержит отрицательную цену или неположительное количество.</exception>
    /// <exception cref="InvalidOperationException">Преобразование дало отрицательную цену.</exception>
    public decimal Process(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(shouldProcess);
        ArgumentNullException.ThrowIfNull(transformPrice);
        ArgumentNullException.ThrowIfNull(calculateItemTotal);

        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderId),
                orderId,
                "Идентификатор заказа должен быть положительным.");
        }

        // Материализуем последовательность один раз: она проверяется и затем обходится повторно.
        IReadOnlyList<OrderItem> orderItems = items as IReadOnlyList<OrderItem> ?? items.ToList();
        ValidateItems(orderItems);

        log?.Invoke($"Заказ #{orderId}: начало обработки, позиций — {orderItems.Count}.");

        decimal total = 0m;
        int processedItemsCount = 0;

        foreach (OrderItem item in orderItems)
        {
            if (!shouldProcess(item))
            {
                log?.Invoke($"Заказ #{orderId}: позиция \"{item.Name}\" исключена из расчёта.");
                continue;
            }

            decimal transformedUnitPrice = transformPrice(item.Price);
            if (transformedUnitPrice < 0m)
            {
                throw new InvalidOperationException(
                    $"Преобразованная цена позиции \"{item.Name}\" не может быть отрицательной.");
            }

            log?.Invoke(
                $"Заказ #{orderId}: цена позиции \"{item.Name}\" изменена " +
                $"с {item.Price:N2} на {transformedUnitPrice:N2} ₽.");

            decimal itemTotal = calculateItemTotal(item, transformedUnitPrice);
            log?.Invoke(
                $"Заказ #{orderId}: стоимость позиции \"{item.Name}\" — {itemTotal:N2} ₽ " +
                $"({item.Quantity} × {transformedUnitPrice:N2} ₽).");

            total += itemTotal;
            processedItemsCount++;
        }

        log?.Invoke(
            $"Заказ #{orderId}: обработка завершена. Обработано позиций — {processedItemsCount}, " +
            $"итог — {total:N2} ₽.");

        OnOrderProcessed(new OrderProcessedEventArgs(orderId, total, processedItemsCount, DateTimeOffset.UtcNow));

        return total;
    }

    /// <summary>
    /// Вызывает событие <see cref="OrderProcessed"/>.
    /// Ошибка одного подписчика не прерывает уведомление остальных.
    /// </summary>
    /// <param name="e">Аргументы события.</param>
    private void OnOrderProcessed(OrderProcessedEventArgs e)
    {
        EventHandler<OrderProcessedEventArgs>? handlers = OrderProcessed;
        if (handlers is null)
        {
            return;
        }

        foreach (EventHandler<OrderProcessedEventArgs> handler in handlers
                     .GetInvocationList()
                     .Cast<EventHandler<OrderProcessedEventArgs>>())
        {
            try
            {
                handler(this, e);
            }
            catch (Exception exception)
            {
                string message =
                    $"Ошибка в обработчике события OrderProcessed: {exception.GetType().Name} — {exception.Message}";

                if (_notificationErrorLog is null)
                {
                    Console.Error.WriteLine(message);
                }
                else
                {
                    _notificationErrorLog(message);
                }
            }
        }
    }

    private static void ValidateItems(IReadOnlyList<OrderItem> items)
    {
        foreach (OrderItem item in items)
        {
            if (item is null)
            {
                throw new ArgumentException("Позиция заказа не может быть null.", nameof(items));
            }

            if (item.Price < 0m)
            {
                throw new ArgumentException(
                    $"Цена товара \"{item.Name}\" не может быть отрицательной.",
                    nameof(items));
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException(
                    $"Количество товара \"{item.Name}\" должно быть положительным.",
                    nameof(items));
            }
        }
    }
}
