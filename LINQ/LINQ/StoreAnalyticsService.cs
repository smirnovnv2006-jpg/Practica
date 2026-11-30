using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Сервис для формирования аналитики магазина.
/// </summary>
public static class StoreAnalyticsService
{
    /// <summary>
    /// Проверяет, что объект не равен null.
    /// </summary>
    private static void CheckNotNull(object value, string paramName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(paramName);
        }
    }

    /// <summary>
    /// Формирует итоговый аналитический отчет.
    /// </summary>
    public static StoreAnalyticsReport BuildReport(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        #region Валидация
        CheckNotNull(categories, nameof(categories));
        CheckNotNull(suppliers, nameof(suppliers));
        CheckNotNull(products, nameof(products));
        CheckNotNull(orders, nameof(orders));

        if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber));
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));
        if (minPrice > maxPrice) throw new ArgumentException("minPrice не может быть больше maxPrice");
        #endregion

        #region Общие показатели
        int totalProducts = products.Count();
        int activeProducts = products.Count(p => p.IsActive);
        int outOfStockProducts = products.Count(p => p.StockQuantity == 0);
        decimal totalStockValue = products.Sum(p => p.Price * p.StockQuantity);

        decimal? averageActiveProductPrice = products
            .Where(p => p.IsActive)
            .Select(p => (decimal?)p.Price)
            .Average();
        #endregion

        #region Каталог (Фильтрация и пагинация)
        // 1. Начинаем с исходного списка товаров
        IEnumerable<Product> filteredProducts = products;

        // 2. Только активные
        filteredProducts = filteredProducts.Where(p => p.IsActive);

        // 3. Если задана минимальная цена
        if (minPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.Price >= minPrice.Value);
        }

        // 4. Если задана максимальная цена
        if (maxPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.Price <= maxPrice.Value);
        }

        // 5. Если задана категория
        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.CategoryId == categoryId.Value);
        }

        // 6. Если задан поиск по тексту (игнорируя регистр)
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filteredProducts = filteredProducts.Where(p =>
                p.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        // 7. Включаем только те, что есть в наличии (остаток > 0)
        filteredProducts = filteredProducts.Where(p => p.StockQuantity > 0);

        // 8. Левое соединение с категориями и поставщиками
        var catalogQuery = 
            from p in filteredProducts
            join c in categories on p.CategoryId equals c.Id into p_c
            from category in p_c.DefaultIfEmpty() // Левое соединение с категориями
            join s in suppliers on p.SupplierId equals s.Id into p_s
            from supplier in p_s.DefaultIfEmpty() // Левое соединение с поставщиками
            select new ProductCatalogItem(
                p.Id,
                p.Name,
                category != null 
                    ? category.Name 
                    : "Неизвестная категория",
                supplier != null 
                    ? supplier.Name 
                    : "Не указан",
                p.Price,
                decimal.Round(p.Price * 1.2m, 2, MidpointRounding.AwayFromZero), // НДС 20%
                p.StockQuantity == 0 
                    ? "Нет в наличии" 
                    : p.StockQuantity <= 5 
                        ? "Мало осталось" 
                        : "В наличии",
                p.IsActive
                );

        // 4. Сортировка
        // Id нужен, чтобы при одинаковой цене и имени порядок не менялся при каждом запуске.
        var sortedCatalog = catalogQuery
            .OrderBy(item => item.Price)
            .ThenBy(item => item.Name)
            .ThenBy(item => item.Id);

        // 5. Пагинация. Обязательно делаем её после OrderBy, иначе страницы будут путаться.
        // ToList() ставим в самом конце, чтобы в память загрузилась только нужная страница, 
        // а не весь список товаров сразу.
        int skipCount = (pageNumber - 1) * pageSize;
        var catalogPage = sortedCatalog
            .Skip(skipCount)
            .Take(pageSize)
            .ToList();
        #endregion

        #region Отчет по категориям
        // 1. Группируем товары по категориям
        var categoryReports = categories
            .GroupJoin(
                products,
                category => category.Id,
                product => product.CategoryId,
                (category, categoryProducts) => new { Category = category, Products = categoryProducts })
            .Select(x =>
            {
                // Превращаем в список, чтобы можно было считать несколько раз
                var prods = x.Products.ToList();

                return new CategoryStockReport(
                    x.Category.Name,
                    prods.Count, // Всего товаров
                    prods.Count(p => p.IsActive), // Активных
                    prods.Count(p => p.StockQuantity > 0), // В наличии
                    prods.Sum(p => p.StockQuantity), // Общий остаток
                    prods.Sum(p => p.Price * p.StockQuantity), // Общая стоимость

                    // Безопасный подсчет средних (если товаров нет, вернет null)
                    prods.Select(p => (decimal?)p.Price).Average(),
                    prods.Select(p => (decimal?)p.Price).Min(),
                    prods.Select(p => (decimal?)p.Price).Max()
                );
            })
            .OrderBy(r => r.CategoryName) // Сортируем по имени категории
            .ToList();
        #endregion

        #region Отчет по продажам (Топ-5)
        // 1. Разворачиваем заказы.
        var flatOrderItems = orders.SelectMany(
            order => order.Items,
            (order, item) => new
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.Quantity * item.UnitPrice // Выручка за эту строчку
            });

        // 2. Приклеиваем название товара
        var joinedItems = flatOrderItems.Join(
            products,
            item => item.ProductId,
            product => product.Id,
            (item, product) => new { Item = item, Product = product });

        // 3. Группируем по товару и считаем итоги
        var topSales = joinedItems
            .GroupBy(x => new { x.Product.Id, x.Product.Name })
            .Select(g => new ProductSalesReport(
                g.Key.Id,
                g.Key.Name,
                g.Sum(x => x.Item.Quantity), // Общее количество проданных единиц

                // Считаем количество уникальных заказов
                g.Select(x => x.Item.OrderId).Distinct().Count(),

                g.Sum(x => x.Item.LineTotal) // Общая выручка
            ))
            // 4. Сортируем по убыванию выручки, затем по количеству, имени и ID
            .OrderByDescending(r => r.Revenue)
            .ThenByDescending(r => r.TotalQuantity)
            .ThenBy(r => r.ProductName)
            .ThenBy(r => r.ProductId)
            // 5. Берем только первые 5 товаров
            .Take(5)
            .ToList();
        #endregion

        return new StoreAnalyticsReport(
            totalProducts,
            activeProducts,
            outOfStockProducts,
            totalStockValue,
            averageActiveProductPrice,
            catalogPage,
            categoryReports,
            topSales);
    }
}