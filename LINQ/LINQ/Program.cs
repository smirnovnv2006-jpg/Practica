using System;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Получаем данные
        var categories = TestDataFactory.GetCategories();
        var suppliers = TestDataFactory.GetSuppliers();
        var products = TestDataFactory.GetProducts();
        var orders = TestDataFactory.GetOrders();

        // 2. Формируем отчет
        var report = StoreAnalyticsService.BuildReport(
            categories, suppliers, products, orders,
            minPrice: null, maxPrice: null, categoryId: null, searchText: null,
            pageNumber: 1, pageSize: 10);

        // 3. Выводим результаты по блокам
        PrintGeneralStats(report);
        PrintCatalog(report);
        PrintCategories(report);
        PrintTopSales(report);

        // 4. Демонстрация специальных возможностей LINQ
        RunLinqDemonstrations(products, categories);
    }

    /// <summary>
    /// Выводит общие показатели.
    /// </summary>
    private static void PrintGeneralStats(StoreAnalyticsReport report)
    {
        Console.WriteLine("\nОБЩИЕ ПОКАЗАТЕЛИ");
        Console.WriteLine($"Всего товаров: {report.TotalProducts}");
        Console.WriteLine($"Активных: {report.ActiveProducts}");
        Console.WriteLine($"Нет в наличии: {report.OutOfStockProducts}");
        Console.WriteLine($"Стоимость склада: {report.TotalStockValue:F2} руб.");
        Console.WriteLine($"Средняя цена активных: {report.AverageActiveProductPrice:F2} руб.");
    }

    /// <summary>
    /// Выводит каталог товаров.
    /// </summary>
    private static void PrintCatalog(StoreAnalyticsReport report)
    {
        Console.WriteLine("\nКАТАЛОГ (страница 1)");
        foreach (var item in report.CatalogPage)
        {
            Console.WriteLine($"{item.Name,-20} | Категория: {item.CategoryName,-15} | Поставщик: {item.SupplierName,-15} | Цена: {item.Price,8:F2} | С НДС: {item.PriceWithTax,8:F2} | {item.StockStatus}");
        }
    }

    /// <summary>
    /// Выводит отчет по категориям.
    /// </summary>
    private static void PrintCategories(StoreAnalyticsReport report)
    {
        Console.WriteLine("\nОТЧЕТ ПО КАТЕГОРИЯМ");
        foreach (var cat in report.Categories)
        {
            Console.WriteLine($"Категория: {cat.CategoryName}");
            Console.WriteLine($"  Товаров: {cat.ProductCount}, Активных: {cat.ActiveProductCount}, В наличии: {cat.InStockProductCount}");
            Console.WriteLine($"  Остаток: {cat.TotalStockQuantity} шт., Стоимость: {cat.TotalStockValue:F2} руб.");
            Console.WriteLine($"  Средняя цена: {cat.AveragePrice:F2}, Мин: {cat.MinPrice:F2}, Макс: {cat.MaxPrice:F2}");
        }
    }

    /// <summary>
    /// Выводит топ-5 продаж.
    /// </summary>
    private static void PrintTopSales(StoreAnalyticsReport report)
    {
        Console.WriteLine("\nТОП-5 ПРОДАЖ");
        foreach (var sale in report.TopSellingProducts)
        {
            Console.WriteLine($"{sale.ProductName,-20} | Куплено: {sale.TotalQuantity,3} шт. | В заказах: {sale.OrdersCount} | Выручка: {sale.Revenue:F2} руб.");
        }
    }

    /// <summary>
    /// Демонстрирует работу методов LINQ.
    /// </summary>
    private static void RunLinqDemonstrations(IEnumerable<Product> products, IEnumerable<Category> categories)
    {
        Console.WriteLine("\nСПЕЦИАЛЬНЫЕ ПРОВЕРКИ (Any, All, First, Single)");

        bool hasOutOfStock = products.Any(p => p.StockQuantity == 0);
        Console.WriteLine($"Есть ли товары не в наличии (Any)? {hasOutOfStock}");

        bool allPricesPositive = products.All(p => p.Price > 0);
        Console.WriteLine($"Все ли цены положительные (All)? {allPricesPositive}");

        var expensiveProduct = products.FirstOrDefault(p => p.Price > 100_000m);
        Console.WriteLine($"Первый товар дороже 100к (FirstOrDefault): {expensiveProduct?.Name ?? "Не найден"}");

        var exactCategory = categories.Single(c => c.Id == 2);
        Console.WriteLine($"Категория с ID 2 (Single): {exactCategory.Name}");

        Console.WriteLine("\nОТЛОЖЕННОЕ ВЫПОЛНЕНИЕ И AsQueryable/AsEnumerable");

        // Отложенное выполнение
        var expensiveQuery = products
            .Where(p => p.Price > 100000)
            .Select(p => p.Name);
        Console.WriteLine("Запрос создан, но не выполнен (ToList не вызывался).");
        var expensiveList = expensiveQuery.ToList();
        Console.WriteLine($"Найдено дорогих товаров после ToList(): {expensiveList.Count}");

        // Демонстрация AsQueryable и AsEnumerable
        IQueryable<Product> dbQuery = products.AsQueryable();
        var queryableResult = dbQuery.Where(p => p.Price > 50000);

        var memoryResult = queryableResult
            .AsEnumerable()
            .Where(p => IsPremiumProduct(p))
            .ToList();

        Console.WriteLine($"Товаров премиум-класса (после AsEnumerable): {memoryResult.Count}");
    }

    /// <summary>
    /// Проверяет, является ли товар премиальным.
    /// </summary>
    private static bool IsPremiumProduct(Product p)
    {
        return p.Name.Contains("Pro") || p.Price > 150000;
    }
}
