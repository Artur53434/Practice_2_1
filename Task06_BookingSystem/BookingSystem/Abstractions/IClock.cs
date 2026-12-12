namespace BookingSystem.Abstractions;

/// <summary>
/// Источник текущего времени.
/// </summary>
public interface IClock
{
    /// <summary>Текущий момент в UTC.</summary>
    DateTimeOffset UtcNow { get; }
}
