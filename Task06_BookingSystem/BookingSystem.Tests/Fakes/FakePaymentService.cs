using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Подставной платёжный шлюз: управляемый результат, исключение и счётчики вызовов.
/// </summary>
public sealed class FakePaymentService : IPaymentService
{
    /// <summary>Результат успешной оплаты.</summary>
    public bool Result { get; set; } = true;

    /// <summary>Исключение, которое нужно выбросить при вызове <see cref="Charge"/>.</summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>Количество вызовов <see cref="Charge"/>.</summary>
    public int ChargeCallCount { get; private set; }

    /// <summary>Сумма последнего списания.</summary>
    public decimal LastAmount { get; private set; }

    /// <summary>Адрес последнего списания.</summary>
    public string? LastCustomerEmail { get; private set; }

    /// <inheritdoc />
    public bool Charge(string customerEmail, decimal amount)
    {
        ChargeCallCount++;
        LastCustomerEmail = customerEmail;
        LastAmount = amount;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Result;
    }
}
