using BookingSystem;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookingSystem.Tests;

[TestClass]
public sealed class BookingServiceTests
{
    // Реквизит и менеджер.
    // null! = "компилятор, не переживай: Setup заполнит поля до любого теста".
    private FakeEventRepository _eventRepository = null!;
    private FakeBookingRepository _bookingRepository = null!;
    private FakePaymentService _paymentService = null!;
    private FakeClock _clock = null!;
    private FakeBookingIdGenerator _idGenerator = null!;
    private BookingService _service = null!;

    // MSTest вызывает это ПЕРЕД каждым тестом: каждый раз свежий мир.
    [TestInitialize]
    public void Setup()
    {
        _eventRepository = new FakeEventRepository
        {
            EventExists = true,
            AvailableSeats = 10
        };
        _bookingRepository = new FakeBookingRepository();
        _paymentService = new FakePaymentService(); // ChargeResult уже true
        _clock = new FakeClock
        {
            UtcNow = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)
        };
        _idGenerator = new FakeBookingIdGenerator
        {
            NextId = new Guid("11111111-1111-1111-1111-111111111111")
        };

        _service = new BookingService(
            _eventRepository, _bookingRepository, _paymentService, _clock, _idGenerator);
    }

    // Сцена "плохая заявка". Один метод, но MSTest прогонит его 4 раза.
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeatsCount_ThrowsAndTouchesNothing(int seatsCount)
    {
        // Arrange: заявка с плохим числом мест, остальное хорошее.
        var request = new BookingRequest(
            EventId: 1,
            CustomerEmail: "anya@mail.ru",
            SeatsCount: seatsCount,
            PricePerSeat: 500m);

        // Act + Assert: ждём именно ArgumentOutOfRangeException.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _service.CreateBooking(request));

        // Assert: менеджер не должен был трогать реквизит вообще.
        Assert.AreEqual(0, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(0, _paymentService.CallsCount);
        Assert.IsEmpty(_bookingRepository.Saved);
    }

    [TestMethod]
    public void CreateBooking_ValidRequestAndPaymentSucceeds_ReturnsConfirmedBooking()
    {
        // Arrange: мир уже хороший из Setup (мероприятие есть, 10 мест, оплата true).
        var request = new BookingRequest(1, "anya@mail.ru", 2, 500m);

        // Act
        Booking result = _service.CreateBooking(request);

        // Assert: сама карточка-результат
        Assert.AreEqual(_idGenerator.NextId, result.Id);
        Assert.AreEqual(_clock.UtcNow, result.CreatedAt);
        Assert.AreEqual(1, result.EventId);
        Assert.AreEqual("anya@mail.ru", result.CustomerEmail);
        Assert.AreEqual(2, result.SeatsCount);
        Assert.AreEqual(1000m, result.TotalAmount);
        Assert.AreEqual(BookingStatus.Confirmed, result.Status);

        // Assert: свидетельские записи реквизита
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(1, _paymentService.CallsCount);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.HasCount(1, _bookingRepository.Saved);
        Assert.AreEqual(result, _bookingRepository.Saved[0]);
    }

    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesReservedSeatsAndSavesFailedBooking()
    {
        // Arrange: то же, что в Setup, НО оплата откажет.
        _paymentService.ChargeResult = false;
        var request = new BookingRequest(1, "anya@mail.ru", 2, 500m);

        // Act
        Booking result = _service.CreateBooking(request);

        // Assert: карточка-результат
        Assert.AreEqual(_idGenerator.NextId, result.Id);
        Assert.AreEqual(_clock.UtcNow, result.CreatedAt);
        Assert.AreEqual(1, result.EventId);
        Assert.AreEqual("anya@mail.ru", result.CustomerEmail);
        Assert.AreEqual(2, result.SeatsCount);
        Assert.AreEqual(1000m, result.TotalAmount);
        Assert.AreEqual(BookingStatus.PaymentFailed, result.Status);

        // Assert: свидетельские записи реквизита
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(1, _paymentService.CallsCount);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.HasCount(1, _bookingRepository.Saved);
        Assert.AreEqual(result, _bookingRepository.Saved[0]);
    }

    [TestMethod]
    public void CreateBooking_PaymentThrows_ReleasesSeatsAndDoesNotSaveBooking()
    {
        // Arrange: банк упадёт.
        _paymentService.ExceptionToThrow = new InvalidOperationException("Банк недоступен");
        var request = new BookingRequest(1, "anya@mail.ru", 2, 500m);

        // Act + Assert: ждём, что сервис пробросит то же исключение.
        Assert.ThrowsExactly<InvalidOperationException>(
            () => _service.CreateBooking(request));

        // Assert: свидетельские записи
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(1, _paymentService.CallsCount);
        Assert.IsEmpty(_bookingRepository.Saved);
    }

    [TestMethod]
    [DataRow(true, 5)]   // мероприятие есть, мест хватает — НЕ должен упасть
    [DataRow(false, 5)]  // мероприятия нет — должен упасть
    [DataRow(true, 1)]   // мест меньше, чем нужно (2) — должен упасть
    public void CreateBooking_AvailabilityCheck_ThrowsOrSucceeds(
    bool eventExists, int availableSeats)
    {
        // Arrange
        _eventRepository.EventExists = eventExists;
        _eventRepository.AvailableSeats = availableSeats;
        var request = new BookingRequest(1, "anya@mail.ru", 2, 500m);

        // Act + Assert
        if (!eventExists || availableSeats < 2)
        {
            Assert.ThrowsExactly<InvalidOperationException>(
                () => _service.CreateBooking(request));
            Assert.AreEqual(0, _eventRepository.ReserveCallsCount);
            Assert.AreEqual(0, _paymentService.CallsCount);
            Assert.IsEmpty(_bookingRepository.Saved);
        }
        else
        {
            // Хороший сценарий — просто проверяем, что не упало
            _service.CreateBooking(request);
            Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        }
    }

    [TestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_ValidRequest_CalculatesCorrectTotalAmount(
    int seats, int price, int expectedTotal)
    {
        // Arrange
        var request = new BookingRequest(1, "anya@mail.ru", seats, price);

        // Act
        Booking result = _service.CreateBooking(request);

        // Assert
        Assert.AreEqual((decimal)expectedTotal, result.TotalAmount);
    }
}