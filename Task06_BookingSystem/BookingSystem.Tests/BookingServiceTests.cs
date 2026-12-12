using BookingSystem.Models;
using BookingSystem.Services;
using BookingSystem.Tests.Fakes;

namespace BookingSystem.Tests;

/// <summary>
/// Модульные тесты сервиса <see cref="BookingService"/>.
/// </summary>
[TestClass]
public sealed class BookingServiceTests
{
    private const int EventId = 42;
    private const string CustomerEmail = "customer@example.com";

    private static readonly Guid ExpectedBookingId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly DateTimeOffset FixedNow = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

    private FakeEventRepository _eventRepository = null!;
    private FakeBookingRepository _bookingRepository = null!;
    private FakePaymentService _paymentService = null!;
    private FakeClock _clock = null!;
    private FakeBookingIdGenerator _idGenerator = null!;
    private BookingService _service = null!;

    /// <summary>
    /// Создаёт новые fake-объекты и сервис перед каждым тестом.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _eventRepository = new FakeEventRepository
        {
            EventExists = true,
            AvailableSeats = 100,
        };
        _bookingRepository = new FakeBookingRepository();
        _paymentService = new FakePaymentService { Result = true };
        _clock = new FakeClock { UtcNow = FixedNow };
        _idGenerator = new FakeBookingIdGenerator { Id = ExpectedBookingId };

        _service = new BookingService(
            _eventRepository,
            _bookingRepository,
            _paymentService,
            _clock,
            _idGenerator);
    }

    /// <summary>
    /// Успешная оплата создаёт подтверждённое бронирование и выполняет все шаги.
    /// </summary>
    [TestMethod]
    public void CreateBooking_ValidRequest_ReturnsConfirmedBooking()
    {
        BookingRequest request = CreateRequest(seatsCount: 2, pricePerSeat: 500m);

        Booking booking = _service.CreateBooking(request);

        Assert.AreEqual(ExpectedBookingId, booking.Id);
        Assert.AreEqual(FixedNow, booking.CreatedAt);
        Assert.AreEqual(2, booking.SeatsCount);
        Assert.AreEqual(1000m, booking.TotalAmount);
        Assert.AreEqual(BookingStatus.Confirmed, booking.Status);

        Assert.AreEqual(1, _eventRepository.ReserveSeatsCallCount);
        Assert.AreEqual(2, _eventRepository.LastReservedSeats);
        Assert.AreEqual(1, _paymentService.ChargeCallCount);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.AreEqual(CustomerEmail, _paymentService.LastCustomerEmail);
        Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
        Assert.AreSame(booking, _bookingRepository.SavedBookings[0]);
    }

    /// <summary>
    /// Отказ оплаты освобождает места и сохраняет бронирование со статусом PaymentFailed.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesReservedSeats()
    {
        _paymentService.Result = false;
        BookingRequest request = CreateRequest(seatsCount: 3, pricePerSeat: 700m);

        Booking booking = _service.CreateBooking(request);

        Assert.AreEqual(BookingStatus.PaymentFailed, booking.Status);
        Assert.AreEqual(1, _eventRepository.ReserveSeatsCallCount);
        Assert.AreEqual(1, _eventRepository.ReleaseSeatsCallCount);
        Assert.AreEqual(3, _eventRepository.LastReleasedSeats);
        Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
        Assert.AreEqual(BookingStatus.PaymentFailed, _bookingRepository.SavedBookings[0].Status);
    }

    /// <summary>
    /// Исключение платёжного сервиса освобождает места, не сохраняет бронирование и пробрасывается дальше.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentThrows_ReleasesSeatsAndDoesNotSave()
    {
        _paymentService.ExceptionToThrow = new InvalidOperationException("Платёжный шлюз недоступен.");
        BookingRequest request = CreateRequest(seatsCount: 2, pricePerSeat: 500m);

        Assert.ThrowsExactly<InvalidOperationException>(() => _service.CreateBooking(request));

        Assert.AreEqual(1, _eventRepository.ReserveSeatsCallCount);
        Assert.AreEqual(1, _eventRepository.ReleaseSeatsCallCount);
        Assert.AreEqual(2, _eventRepository.LastReleasedSeats);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }

    /// <summary>
    /// Некорректное количество мест отклоняется до любых внешних вызовов.
    /// </summary>
    /// <param name="seatsCount">Некорректное количество мест.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeatsCount_ThrowsArgumentOutOfRangeException(int seatsCount)
    {
        BookingRequest request = CreateRequest(seatsCount, pricePerSeat: 100m);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _service.CreateBooking(request));

        AssertNoExternalActions();
    }

    /// <summary>
    /// Несуществующее мероприятие приводит к InvalidOperationException без резервирования и оплаты.
    /// </summary>
    [TestMethod]
    public void CreateBooking_EventDoesNotExist_ThrowsInvalidOperationException()
    {
        _eventRepository.EventExists = false;
        BookingRequest request = CreateRequest(seatsCount: 1, pricePerSeat: 100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => _service.CreateBooking(request));

        Assert.AreEqual(1, _eventRepository.ExistsCallCount);
        Assert.AreEqual(0, _eventRepository.GetAvailableSeatsCallCount);
        Assert.AreEqual(0, _eventRepository.ReserveSeatsCallCount);
        Assert.AreEqual(0, _eventRepository.ReleaseSeatsCallCount);
        Assert.AreEqual(0, _paymentService.ChargeCallCount);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }

    /// <summary>
    /// Нехватка мест приводит к InvalidOperationException без резервирования и оплаты.
    /// </summary>
    [TestMethod]
    public void CreateBooking_NotEnoughSeats_ThrowsInvalidOperationException()
    {
        _eventRepository.AvailableSeats = 1;
        BookingRequest request = CreateRequest(seatsCount: 2, pricePerSeat: 100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => _service.CreateBooking(request));

        Assert.AreEqual(1, _eventRepository.ExistsCallCount);
        Assert.AreEqual(1, _eventRepository.GetAvailableSeatsCallCount);
        Assert.AreEqual(0, _eventRepository.ReserveSeatsCallCount);
        Assert.AreEqual(0, _eventRepository.ReleaseSeatsCallCount);
        Assert.AreEqual(0, _paymentService.ChargeCallCount);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }

    /// <summary>
    /// Итоговая сумма рассчитывается как количество мест, умноженное на цену места.
    /// </summary>
    /// <param name="seatsCount">Количество мест.</param>
    /// <param name="pricePerSeat">Цена места.</param>
    /// <param name="expectedTotal">Ожидаемая сумма.</param>
    [TestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_ValidSeatsAndPrice_CalculatesTotalAmount(
        int seatsCount,
        int pricePerSeat,
        int expectedTotal)
    {
        BookingRequest request = CreateRequest(seatsCount, pricePerSeat);

        Booking booking = _service.CreateBooking(request);

        Assert.AreEqual((decimal)expectedTotal, booking.TotalAmount);
        Assert.AreEqual(BookingStatus.Confirmed, booking.Status);
    }

    /// <summary>
    /// Null-запрос отклоняется.
    /// </summary>
    [TestMethod]
    public void CreateBooking_NullRequest_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => _service.CreateBooking(null!));
        AssertNoExternalActions();
    }

    /// <summary>
    /// Некорректный email отклоняется до любых внешних вызовов.
    /// </summary>
    /// <param name="email">Некорректный адрес.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("invalid-email")]
    public void CreateBooking_InvalidEmail_ThrowsArgumentException(string email)
    {
        var request = new BookingRequest(EventId, email, SeatsCount: 1, PricePerSeat: 100m);

        Assert.ThrowsExactly<ArgumentException>(() => _service.CreateBooking(request));
        AssertNoExternalActions();
    }

    /// <summary>
    /// Неположительная цена места отклоняется до любых внешних вызовов.
    /// </summary>
    /// <param name="pricePerSeat">Некорректная цена.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void CreateBooking_NonPositivePrice_ThrowsArgumentOutOfRangeException(int pricePerSeat)
    {
        BookingRequest request = CreateRequest(seatsCount: 1, pricePerSeat);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _service.CreateBooking(request));
        AssertNoExternalActions();
    }

    private static BookingRequest CreateRequest(int seatsCount, decimal pricePerSeat) =>
        new(EventId, CustomerEmail, seatsCount, pricePerSeat);

    private void AssertNoExternalActions()
    {
        Assert.AreEqual(0, _eventRepository.ExistsCallCount);
        Assert.AreEqual(0, _eventRepository.GetAvailableSeatsCallCount);
        Assert.AreEqual(0, _eventRepository.ReserveSeatsCallCount);
        Assert.AreEqual(0, _eventRepository.ReleaseSeatsCallCount);
        Assert.AreEqual(0, _paymentService.ChargeCallCount);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }
}
