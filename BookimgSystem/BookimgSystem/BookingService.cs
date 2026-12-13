namespace BookingSystem;

// Статус бронирования: возможны только два исхода.
public enum BookingStatus
{
    Confirmed,
    PaymentFailed
}

// Заявка: что попросил клиент.
public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);

// Состоявшийся факт: что получилось в итоге.
public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);

// Контракт «хранилище мероприятий и мест».
public interface IEventRepository
{
    bool Exists(int eventId);
    int GetAvailableSeats(int eventId);
    void ReserveSeats(int eventId, int seatsCount);
    void ReleaseSeats(int eventId, int seatsCount);
}

// Контракт «хранилище бронирований».
public interface IBookingRepository
{
    void Save(Booking booking);
}

// Контракт «платёжный шлюз».
public interface IPaymentService
{
    bool Charge(string customerEmail, decimal amount);
}

// Контракт «часы»: откуда брать текущее время.
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

// Контракт «генератор идентификаторов».
public interface IBookingIdGenerator
{
    Guid Create();
}

public sealed class BookingService
{
    // Зависимости сервиса. Сервис сам их НЕ создаёт — получает снаружи.
    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IPaymentService _paymentService;
    private readonly IClock _clock;
    private readonly IBookingIdGenerator _idGenerator;

    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    public Booking CreateBooking(BookingRequest request)
    {
        // === ЭТАП 1. Валидация входных данных ===

        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (request.EventId < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(request.EventId));
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !request.CustomerEmail.Contains('@'))
        {
            throw new ArgumentException("Некорректный email", nameof(request.CustomerEmail));
        }

        if (request.SeatsCount < 1 || request.SeatsCount > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(request.SeatsCount));
        }

        if (request.PricePerSeat <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.PricePerSeat));
        }

        // === ЭТАП 2. Проверка доступности ===
        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException("Мероприятие не существует.");
        }

        if (_eventRepository.GetAvailableSeats(request.EventId) < request.SeatsCount)
        {
            throw new InvalidOperationException("Недостаточно свободных мест.");
        }

        // === ЭТАП 3. Подготовка данных карточки ===
        decimal totalAmount = request.SeatsCount * request.PricePerSeat;
        Guid id = _idGenerator.Create();
        DateTimeOffset createdAt = _clock.UtcNow;

        // === ЭТАП 4. Резервируем места ===
        _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

        // === ЭТАП 5. Оплата ===
        bool paymentOk;
        try
        {
            paymentOk = _paymentService.Charge(request.CustomerEmail, totalAmount);
        }
        catch
        {
            // Банк упал: возвращаем места и пробрасываем ошибку дальше.
            _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
            throw;
        }

        // === ЭТАП 6. Карточка-результат ===
        BookingStatus status = paymentOk
            ? BookingStatus.Confirmed
            : BookingStatus.PaymentFailed;

        if (!paymentOk)
        {
            _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
        }

        var booking = new Booking(
            id,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            status);

        _bookingRepository.Save(booking);
        return booking;
    }
}