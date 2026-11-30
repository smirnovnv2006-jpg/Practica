using System;
using System.Collections.Generic;
public sealed record Category(
    int Id,
    string Name);
public sealed record Supplier(
    int Id,
    string Name,
    decimal Rating);
public sealed record Product(
    int Id,
    string Name,
    int CategoryId,
    int? SupplierId,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);
public sealed record OrderItem(
    int ProductId,
    int Quantity,
    decimal UnitPrice);
public sealed record Order(
    int Id,
    int CustomerId,
    DateTime CreatedAt,
    IReadOnlyList<OrderItem> Items);

public sealed record ProductCatalogItem(
    int Id,
    string Name,
    string CategoryName,
    string SupplierName,
    decimal Price,
    decimal PriceWithTax,
    string StockStatus,
    bool IsActive);

public sealed record StoreAnalyticsReport(
    int TotalProducts,
    int ActiveProducts,
    int OutOfStockProducts,
    decimal TotalStockValue,
    decimal? AverageActiveProductPrice,
    IReadOnlyList<ProductCatalogItem> CatalogPage,
    IReadOnlyList<CategoryStockReport> Categories,
    IReadOnlyList<ProductSalesReport> TopSellingProducts);
public sealed record CategoryStockReport(
    string CategoryName,
    int ProductCount,
    int ActiveProductCount,
    int InStockProductCount,
    int TotalStockQuantity,
    decimal TotalStockValue,
    decimal? AveragePrice,
    decimal? MinPrice,
    decimal? MaxPrice);
public sealed record ProductSalesReport(
    int ProductId,
    string ProductName,
    int TotalQuantity,
    int OrdersCount,
    decimal Revenue);