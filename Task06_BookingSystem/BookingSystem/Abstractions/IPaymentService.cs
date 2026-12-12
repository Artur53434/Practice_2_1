namespace BookingSystem.Abstractions;

/// <summary>
/// Платёжный шлюз.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Списывает денежные средства.
    /// </summary>
    /// <param name="customerEmail">Электронная почта покупателя.</param>
    /// <param name="amount">Сумма списания.</param>
    /// <returns><see langword="true"/>, если оплата прошла.</returns>
    bool Charge(string customerEmail, decimal amount);
}
