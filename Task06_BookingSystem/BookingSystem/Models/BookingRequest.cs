namespace BookingSystem.Models;

/// <summary>
/// Запрос на бронирование мест на мероприятии.
/// </summary>
/// <param name="EventId">Идентификатор мероприятия.</param>
/// <param name="CustomerEmail">Электронная почта покупателя.</param>
/// <param name="SeatsCount">Количество мест (от 1 до 10).</param>
/// <param name="PricePerSeat">Цена одного места.</param>
public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);
