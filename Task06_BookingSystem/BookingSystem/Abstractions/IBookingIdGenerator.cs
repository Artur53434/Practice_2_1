namespace BookingSystem.Abstractions;

/// <summary>
/// Генератор идентификаторов бронирований.
/// </summary>
public interface IBookingIdGenerator
{
    /// <summary>
    /// Создаёт новый идентификатор.
    /// </summary>
    /// <returns>Уникальный идентификатор бронирования.</returns>
    Guid Create();
}
