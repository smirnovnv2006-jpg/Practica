/// <summary>
/// Товар в заказе.
/// </summary>
public sealed class OrderItem
{
    public OrderItem(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }
}
/// <summary>
/// Данные события об успешной обработке заказа.
/// </summary>
public sealed class OrderProcessedEventArgs : EventArgs
{
    public OrderProcessedEventArgs(
        int orderId,
        decimal total,
        int processedItemsCount,
        DateTimeOffset processedAt)
    {
        OrderId = orderId;
        Total = total;
        ProcessedItemsCount = processedItemsCount;
        ProcessedAt = processedAt;
    }

    public int OrderId { get; }
    public decimal Total { get; }
    public int ProcessedItemsCount { get; }
    public DateTimeOffset ProcessedAt { get; }
}

/// <summary>
/// Делегат для расчета стоимости одной позиции.
/// </summary>
public delegate decimal ItemTotalCalculator(
    OrderItem item,
    decimal transformedUnitPrice);

/// <summary>
/// Сервис для обработки заказов.
/// </summary>
public sealed class OrderProcessor
{
    public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

    /// <summary>
    /// Обрабатывает заказ, применяя фильтрацию, скидки и расчет стоимости.
    /// </summary>
    public decimal Process(
    int orderId,
    IEnumerable<OrderItem> items,
    Predicate<OrderItem> shouldProcess,      // передадут функцию-фильтр
    Func<decimal, decimal> transformPrice,   // передадут функцию-скидку
    ItemTotalCalculator calculateItemTotal,  // передадут функцию-расчет
    Action<string>? log = null)              // передадут функцию-логгер
    {
        // 1. Проверка на null
        if (items == null) throw new ArgumentNullException(nameof(items));
        if (shouldProcess == null) throw new ArgumentNullException(nameof(shouldProcess));
        if(transformPrice == null) throw new ArgumentNullException(nameof(transformPrice));
        if(calculateItemTotal == null) throw new ArgumentNullException(nameof(calculateItemTotal));

        // 2. Проверка orderId
        if(orderId<=0) throw new ArgumentOutOfRangeException(nameof(orderId),"ID заказа должно быть положительное");

        decimal totalSum = 0;
        int processedItemsCount = 0;

        log?.Invoke($"Начата обработка заказа {orderId}");

        foreach(var item in items)
        {
            if (item.Price < 0) throw new ArgumentException($"Цена товара {item.Price} не может быть отрицательной");
            if (item.Quantity <= 0) throw new ArgumentException($"Количество товара {item.Quantity} должно быть положительным");

            if(!shouldProcess(item))
            {
                log?.Invoke($"Товар {item.Name} исключён из расчёта");
                continue;
            }

            decimal transformedPrice = transformPrice(item.Price);
            log?.Invoke($"Цена товара {item.Name} преобразована: {item.Price} -> {transformedPrice}");

            decimal itemTotal = calculateItemTotal(item, transformedPrice);
            log?.Invoke($"Стоимость позиции {item.Name}: {itemTotal}");

            totalSum += itemTotal;
            processedItemsCount++;
        }

        log?.Invoke($"Обработка заказа {orderId} завершена. Итог: {totalSum}");

        var eventArgs = new OrderProcessedEventArgs(orderId, totalSum, processedItemsCount, DateTimeOffset.UtcNow);
        OnOrderProcessed(eventArgs);

        return totalSum;
    }

    private void OnOrderProcessed(OrderProcessedEventArgs e)
    {
        OrderProcessed?.Invoke(this, e);
    }
}