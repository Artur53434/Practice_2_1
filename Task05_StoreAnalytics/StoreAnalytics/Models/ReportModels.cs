namespace StoreAnalytics.Models;

/// <summary>
/// Элемент каталога товаров.
/// </summary>
/// <param name="Id">Идентификатор товара.</param>
/// <param name="Name">Наименование.</param>
/// <param name="CategoryName">Название категории.</param>
/// <param name="SupplierName">Название поставщика или текст «Не указан».</param>
/// <param name="Price">Цена без НДС.</param>
/// <param name="PriceWithTax">Цена с НДС 20 %.</param>
/// <param name="StockStatus">Текстовый статус остатка.</param>
/// <param name="IsActive">Признак активности товара.</param>
public sealed record ProductCatalogItem(
    int Id,
    string Name,
    string CategoryName,
    string SupplierName,
    decimal Price,
    decimal PriceWithTax,
    string StockStatus,
    bool IsActive);

/// <summary>
/// Итоговый аналитический отчёт магазина.
/// </summary>
/// <param name="TotalProducts">Общее число товаров.</param>
/// <param name="ActiveProducts">Число активных товаров.</param>
/// <param name="OutOfStockProducts">Число товаров с нулевым остатком.</param>
/// <param name="TotalStockValue">Суммарная стоимость запасов.</param>
/// <param name="AverageActiveProductPrice">Средняя цена активных товаров или <see langword="null"/>.</param>
/// <param name="CatalogPage">Страница каталога.</param>
/// <param name="Categories">Отчёт по категориям.</param>
/// <param name="TopSellingProducts">Топ-5 товаров по продажам.</param>
public sealed record StoreAnalyticsReport(
    int TotalProducts,
    int ActiveProducts,
    int OutOfStockProducts,
    decimal TotalStockValue,
    decimal? AverageActiveProductPrice,
    IReadOnlyList<ProductCatalogItem> CatalogPage,
    IReadOnlyList<CategoryStockReport> Categories,
    IReadOnlyList<ProductSalesReport> TopSellingProducts);

/// <summary>
/// Отчёт по остаткам одной категории.
/// </summary>
/// <param name="CategoryName">Название категории.</param>
/// <param name="ProductCount">Общее число товаров.</param>
/// <param name="ActiveProductCount">Число активных товаров.</param>
/// <param name="InStockProductCount">Число товаров с ненулевым остатком.</param>
/// <param name="TotalStockQuantity">Суммарный остаток.</param>
/// <param name="TotalStockValue">Суммарная стоимость запасов.</param>
/// <param name="AveragePrice">Средняя цена или <see langword="null"/> для пустой категории.</param>
/// <param name="MinPrice">Минимальная цена или <see langword="null"/>.</param>
/// <param name="MaxPrice">Максимальная цена или <see langword="null"/>.</param>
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

/// <summary>
/// Отчёт по продажам одного товара.
/// </summary>
/// <param name="ProductId">Идентификатор товара.</param>
/// <param name="ProductName">Наименование товара.</param>
/// <param name="TotalQuantity">Всего продано единиц.</param>
/// <param name="OrdersCount">Число уникальных заказов.</param>
/// <param name="Revenue">Выручка.</param>
public sealed record ProductSalesReport(
    int ProductId,
    string ProductName,
    int TotalQuantity,
    int OrdersCount,
    decimal Revenue);

/// <summary>
/// Группировка товаров по категории и ценовому диапазону.
/// </summary>
/// <param name="CategoryName">Название категории.</param>
/// <param name="LowerBound">Нижняя граница диапазона включительно.</param>
/// <param name="UpperBound">Верхняя граница диапазона исключительно.</param>
/// <param name="ProductCount">Число товаров в группе.</param>
/// <param name="TotalStockValue">Стоимость запасов группы.</param>
public sealed record PriceRangeGroup(
    string CategoryName,
    decimal LowerBound,
    decimal UpperBound,
    int ProductCount,
    decimal TotalStockValue);
