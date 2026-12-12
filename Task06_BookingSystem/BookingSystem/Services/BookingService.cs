using BookingSystem.Abstractions;
using BookingSystem.Models;

namespace BookingSystem.Services;

/// <summary>
/// Сервис бронирования мест: валидация запроса, резервирование, оплата и сохранение.
/// </summary>
public sealed class BookingService
{
    private const int MinSeatsCount = 1;
    private const int MaxSeatsCount = 10;

    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IPaymentService _paymentService;
    private readonly IClock _clock;
    private readonly IBookingIdGenerator _idGenerator;

    /// <summary>
    /// Создаёт сервис бронирования.
    /// </summary>
    /// <param name="eventRepository">Репозиторий мероприятий.</param>
    /// <param name="bookingRepository">Репозиторий бронирований.</param>
    /// <param name="paymentService">Платёжный шлюз.</param>
    /// <param name="clock">Источник времени.</param>
    /// <param name="idGenerator">Генератор идентификаторов.</param>
    /// <exception cref="ArgumentNullException">Любая зависимость равна <see langword="null"/>.</exception>
    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        ArgumentNullException.ThrowIfNull(eventRepository);
        ArgumentNullException.ThrowIfNull(bookingRepository);
        ArgumentNullException.ThrowIfNull(paymentService);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(idGenerator);

        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>
    /// Создаёт бронирование, резервирует места и выполняет оплату.
    /// </summary>
    /// <param name="request">Запрос на бронирование.</param>
    /// <returns>Созданное бронирование.</returns>
    /// <exception cref="ArgumentNullException">Запрос равен <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Некорректный идентификатор мероприятия, количество мест или цена места.
    /// </exception>
    /// <exception cref="ArgumentException">Некорректный адрес электронной почты.</exception>
    /// <exception cref="InvalidOperationException">
    /// Мероприятие не существует или свободных мест недостаточно.
    /// </exception>
    public Booking CreateBooking(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateRequest(request);

        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException($"Мероприятие с идентификатором {request.EventId} не найдено.");
        }

        int availableSeats = _eventRepository.GetAvailableSeats(request.EventId);
        if (availableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException(
                $"Недостаточно свободных мест: запрошено {request.SeatsCount}, доступно {availableSeats}.");
        }

        decimal totalAmount = request.SeatsCount * request.PricePerSeat;
        Guid bookingId = _idGenerator.Create();
        DateTimeOffset createdAt = _clock.UtcNow;

        _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

        bool isPaymentSuccessful;
        try
        {
            isPaymentSuccessful = _paymentService.Charge(request.CustomerEmail, totalAmount);
        }
        catch
        {
            // При сбое платёжного шлюза резерв освобождается, исходное исключение не подменяется.
            _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
            throw;
        }

        if (!isPaymentSuccessful)
        {
            _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
        }

        var booking = new Booking(
            bookingId,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            isPaymentSuccessful ? BookingStatus.Confirmed : BookingStatus.PaymentFailed);

        _bookingRepository.Save(booking);
        return booking;
    }

    private static void ValidateRequest(BookingRequest request)
    {
        if (request.EventId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                request.EventId,
                "Идентификатор мероприятия должен быть положительным.");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !request.CustomerEmail.Contains('@'))
        {
            throw new ArgumentException("Адрес электронной почты должен быть непустым и содержать символ '@'.", nameof(request));
        }

        if (request.SeatsCount is < MinSeatsCount or > MaxSeatsCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                request.SeatsCount,
                $"Количество мест должно быть от {MinSeatsCount} до {MaxSeatsCount}.");
        }

        if (request.PricePerSeat <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                request.PricePerSeat,
                "Цена места должна быть больше нуля.");
        }
    }
}
