using System;
using System.Collections.Generic;

public static class TestDataFactory
{
    public static List<Category> GetCategories()
    {
        return new List<Category>
        {
            new Category(1, "Смартфоны"),
            new Category(2, "Ноутбуки"),
            new Category(3, "Аксессуары"),
            new Category(4, "Аудио"),
            new Category(5, "Умный дом") // Пустая категория
        };
    }

    public static List<Supplier> GetSuppliers()
    {
        return new List<Supplier>
        {
            new Supplier(1, "ТехноМир", 4.5m),
            new Supplier(2, "Электроника Плюс", 4.8m),
            new Supplier(3, "ГаджетСтор", 3.9m),
            new Supplier(4, "МегаБайт", 4.1m),
            new Supplier(5, "АйТиТрейд", 4.9m) // Без товаров
        };
    }

    public static List<Product> GetProducts()
    {
        var date = new DateTime(2026, 1, 15);
        return new List<Product>
        {
            new Product(1, "iPhone 15", 1, 1, 90000m, 10, true, date),
            new Product(2, "Samsung S24", 1, 2, 80000m, 5, true, date),
            new Product(3, "Xiaomi 14", 1, 3, 60000m, 0, true, date), // Остаток 0
            new Product(4, "Pixel 8", 1, null, 70000m, 3, true, date), // Без поставщика
            new Product(5, "MacBook Pro", 2, 1, 200000m, 2, true, date),
            new Product(6, "Asus ROG", 2, 2, 150000m, 4, true, date),
            new Product(7, "Lenovo IdeaPad", 2, 3, 50000m, 8, true, date),
            new Product(8, "Acer Aspire", 2, 4, 60000m, 0, false, date), // Неактивен, остаток 0
            new Product(9, "Чехол для iPhone", 3, 1, 2000m, 50, true, date),
            new Product(10, "Зарядка Type-C", 3, 2, 1500m, 100, true, date),
            new Product(11, "Стекло защитное", 3, 3, 500m, 200, true, date),
            new Product(12, "Кабель HDMI", 3, 4, 1000m, 30, true, date),
            new Product(13, "Подставка для ноутбука", 3, null, 2500m, 15, true, date),
            new Product(14, "AirPods Pro", 4, 1, 25000m, 20, true, date),
            new Product(15, "Sony WH-1000XM5", 4, 2, 35000m, 7, true, date),
            new Product(16, "JBL Tune", 4, 3, 5000m, 40, true, date),
            new Product(17, "Колонка Xiaomi", 4, 4, 5000m, 12, false, date), // Неактивен
            new Product(18, "Чехол силиконовый", 3, 1, 2000m, 25, true, date), // Одинаковая цена
            new Product(19, "Чехол прозрачный", 3, 2, 2000m, 15, true, date), // Одинаковая цена
            new Product(20, "Микрофон", 4, 1, 8000m, 5, true, date) // Не куплен ни разу
        };
    }

    public static List<Order> GetOrders()
    {
        var d1 = new DateTime(2026, 2, 1);
        return new List<Order>
        {
            new Order(1, 101, d1, new List<OrderItem> { new OrderItem(1, 1, 90000m), new OrderItem(9, 2, 2000m) }),
            new Order(2, 102, d1.AddDays(1), new List<OrderItem> { new OrderItem(1, 1, 90000m), new OrderItem(14, 1, 25000m) }),
            new Order(3, 103, d1.AddDays(2), new List<OrderItem> { new OrderItem(5, 1, 200000m) }),
            new Order(4, 104, d1.AddDays(3), new List<OrderItem> { new OrderItem(11, 3, 500m), new OrderItem(12, 1, 1000m) }),
            new Order(5, 105, d1.AddDays(4), new List<OrderItem> { new OrderItem(2, 1, 80000m) }),
            new Order(6, 106, d1.AddDays(5), new List<OrderItem> { new OrderItem(14, 1, 25000m) }),
            new Order(7, 107, d1.AddDays(6), new List<OrderItem> { new OrderItem(6, 1, 150000m) }),
            new Order(8, 108, d1.AddDays(7), new List<OrderItem> { new OrderItem(15, 1, 35000m) })
        };
    }
}
