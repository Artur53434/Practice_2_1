using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Подставной репозиторий мероприятий с управляемым состоянием и счётчиками вызовов.
/// </summary>
public sealed class FakeEventRepository : IEventRepository
{
    /// <summary>Признак существования мероприятия.</summary>
    public bool EventExists { get; set; } = true;

    /// <summary>Число свободных мест.</summary>
    public int AvailableSeats { get; set; } = 100;

    /// <summary>Количество вызовов <see cref="Exists"/>.</summary>
    public int ExistsCallCount { get; private set; }

    /// <summary>Количество вызовов <see cref="GetAvailableSeats"/>.</summary>
    public int GetAvailableSeatsCallCount { get; private set; }

    /// <summary>Количество вызовов <see cref="ReserveSeats"/>.</summary>
    public int ReserveSeatsCallCount { get; private set; }

    /// <summary>Количество вызовов <see cref="ReleaseSeats"/>.</summary>
    public int ReleaseSeatsCallCount { get; private set; }

    /// <summary>Количество мест в последнем резервировании.</summary>
    public int LastReservedSeats { get; private set; }

    /// <summary>Количество мест в последнем освобождении.</summary>
    public int LastReleasedSeats { get; private set; }

    /// <inheritdoc />
    public bool Exists(int eventId)
    {
        ExistsCallCount++;
        return EventExists;
    }

    /// <inheritdoc />
    public int GetAvailableSeats(int eventId)
    {
        GetAvailableSeatsCallCount++;
        return AvailableSeats;
    }

    /// <inheritdoc />
    public void ReserveSeats(int eventId, int seatsCount)
    {
        ReserveSeatsCallCount++;
        LastReservedSeats = seatsCount;
        AvailableSeats -= seatsCount;
    }

    /// <inheritdoc />
    public void ReleaseSeats(int eventId, int seatsCount)
    {
        ReleaseSeatsCallCount++;
        LastReleasedSeats = seatsCount;
        AvailableSeats += seatsCount;
    }
}
