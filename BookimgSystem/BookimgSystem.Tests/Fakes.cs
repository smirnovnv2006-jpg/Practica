using BookingSystem;

namespace BookingSystem.Tests;

// Поддельные часы: возвращают время, которое выставит тест.
public sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; set; }
}

// Поддельный генератор: возвращает Guid, который выставит тест.
public sealed class FakeBookingIdGenerator : IBookingIdGenerator
{
    public Guid NextId { get; set; }

    public Guid Create() => NextId;
}

// Поддельное хранилище: складывает брони в список в памяти.
public sealed class FakeBookingRepository : IBookingRepository
{
    public List<Booking> Saved { get; } = new();

    public void Save(Booking booking) => Saved.Add(booking);
}

// Поддельное хранилище мероприятий и мест.
public sealed class FakeEventRepository : IEventRepository
{
    // Настройки сценария: тест выставляет их заранее.
    public bool EventExists { get; set; }
    public int AvailableSeats { get; set; }

    // Следы вызовов: снаружи читать можно, менять — нельзя.
    public int ReserveCallsCount { get; private set; }
    public int ReleaseCallsCount { get; private set; }

    // Для наших тестов хватает одного мероприятия, поэтому eventId игнорируем.
    public bool Exists(int eventId) => EventExists;

    public int GetAvailableSeats(int eventId) => AvailableSeats;

    public void ReserveSeats(int eventId, int seatsCount)
    {
        ReserveCallsCount++;
        AvailableSeats -= seatsCount;
    }

    public void ReleaseSeats(int eventId, int seatsCount)
    {
        ReleaseCallsCount++;
        AvailableSeats += seatsCount;
    }
}

// Поддельный платёжный шлюз.
public sealed class FakePaymentService : IPaymentService
{
    // Настройки сценария.
    public bool ChargeResult { get; set; } = true;
    public Exception? ExceptionToThrow { get; set; }

    // Следы вызовов.
    public int CallsCount { get; private set; }
    public decimal LastAmount { get; private set; }

    public bool Charge(string customerEmail, decimal amount)
    {
        CallsCount++;
        LastAmount = amount;

        if(ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }
        return ChargeResult;
    }
}