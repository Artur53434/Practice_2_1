namespace BookingSystem.Abstractions;

/// <summary>
/// Репозиторий мероприятий и их мест.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Проверяет, существует ли мероприятие.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <returns><see langword="true"/>, если мероприятие существует.</returns>
    bool Exists(int eventId);

    /// <summary>
    /// Возвращает число свободных мест.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <returns>Количество доступных мест.</returns>
    int GetAvailableSeats(int eventId);

    /// <summary>
    /// Резервирует места.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="seatsCount">Количество мест.</param>
    void ReserveSeats(int eventId, int seatsCount);

    /// <summary>
    /// Освобождает ранее зарезервированные места.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="seatsCount">Количество мест.</param>
    void ReleaseSeats(int eventId, int seatsCount);
}
