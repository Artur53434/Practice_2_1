using BookingSystem.Models;

namespace BookingSystem.Abstractions;

/// <summary>
/// Репозиторий бронирований.
/// </summary>
public interface IBookingRepository
{
    /// <summary>
    /// Сохраняет бронирование.
    /// </summary>
    /// <param name="booking">Сохраняемое бронирование.</param>
    void Save(Booking booking);
}
