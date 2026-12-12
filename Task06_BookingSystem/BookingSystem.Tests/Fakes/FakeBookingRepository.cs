using BookingSystem.Abstractions;
using BookingSystem.Models;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Подставной репозиторий бронирований, сохраняющий объекты в памяти.
/// </summary>
public sealed class FakeBookingRepository : IBookingRepository
{
    private readonly List<Booking> _savedBookings = [];

    /// <summary>Сохранённые бронирования.</summary>
    public IReadOnlyList<Booking> SavedBookings => _savedBookings;

    /// <inheritdoc />
    public void Save(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        _savedBookings.Add(booking);
    }
}
