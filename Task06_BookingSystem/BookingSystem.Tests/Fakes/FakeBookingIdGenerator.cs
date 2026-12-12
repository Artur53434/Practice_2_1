using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Подставной генератор идентификаторов с заранее заданным значением.
/// </summary>
public sealed class FakeBookingIdGenerator : IBookingIdGenerator
{
    /// <summary>Идентификатор, который будет возвращён.</summary>
    public Guid Id { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    /// <summary>Количество вызовов <see cref="Create"/>.</summary>
    public int CreateCallCount { get; private set; }

    /// <inheritdoc />
    public Guid Create()
    {
        CreateCallCount++;
        return Id;
    }
}
