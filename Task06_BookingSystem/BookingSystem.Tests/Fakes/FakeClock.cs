using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Подставные часы с фиксированным временем.
/// </summary>
public sealed class FakeClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow { get; set; } = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
}
