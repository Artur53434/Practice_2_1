namespace BookingSystem.Models;

/// <summary>
/// Статус бронирования.
/// </summary>
public enum BookingStatus
{
    /// <summary>Бронирование подтверждено, оплата прошла.</summary>
    Confirmed,

    /// <summary>Оплата не прошла, места освобождены.</summary>
    PaymentFailed,
}
