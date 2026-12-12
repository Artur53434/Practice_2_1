namespace BookingSystem.Models;

/// <summary>
/// Созданное бронирование.
/// </summary>
/// <param name="Id">Уникальный идентификатор бронирования.</param>
/// <param name="EventId">Идентификатор мероприятия.</param>
/// <param name="CustomerEmail">Электронная почта покупателя.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="TotalAmount">Итоговая сумма.</param>
/// <param name="CreatedAt">Момент создания бронирования в UTC.</param>
/// <param name="Status">Статус бронирования.</param>
public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);
