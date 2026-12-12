using System.Globalization;
using StoreAnalytics.Models;

namespace StoreAnalytics.Presentation;

/// <summary>
/// Выводит аналитический отчёт в текстовом виде.
/// </summary>
public sealed class ConsoleReportWriter
{
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly TextWriter _output;

    /// <summary>
    /// Создаёт писатель отчёта.
    /// </summary>
    /// <param name="output">Поток вывода. Если не задан, используется <see cref="Console.Out"/>.</param>
    public ConsoleReportWriter(TextWriter? output = null)
    {
        _output = output ?? Console.Out;
    }

    /// <summary>
    /// Выводит итоговый отчёт магазина.
    /// </summary>
    /// <param name="report">Сформированный отчёт.</param>
    public void Write(StoreAnalyticsReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        WriteTotals(report);
        WriteCatalog(report.CatalogPage);
        WriteCategories(report.Categories);
        WriteTopSellingProducts(report.TopSellingProducts);
    }

    /// <summary>
    /// Выводит дополнительную группировку по ценовым диапазонам.
    /// </summary>
    /// <param name="groups">Группы товаров.</param>
    public void WritePriceRanges(IReadOnlyList<PriceRangeGroup> groups)
    {
        ArgumentNullException.ThrowIfNull(groups);

        _output.WriteLine();
        _output.WriteLine("=== Товары по категориям и ценовым диапазонам (шаг 500 ₽) ===");

        foreach (PriceRangeGroup group in groups)
        {
            _output.WriteLine(
                $"{group.CategoryName}: {FormatMoney(group.LowerBound)}–{FormatMoney(group.UpperBound)} — " +
                $"{group.ProductCount} тов., запасы на {FormatMoney(group.TotalStockValue)}.");
        }
    }

    private void WriteTotals(StoreAnalyticsReport report)
    {
        _output.WriteLine("=== Общие показатели ===");
        _output.WriteLine($"Всего товаров: {report.TotalProducts}.");
        _output.WriteLine($"Активных товаров: {report.ActiveProducts}.");
        _output.WriteLine($"Товаров без остатка: {report.OutOfStockProducts}.");
        _output.WriteLine($"Стоимость запасов: {FormatMoney(report.TotalStockValue)}.");
        _output.WriteLine(
            $"Средняя цена активного товара: {FormatNullableMoney(report.AverageActiveProductPrice)}.");
    }

    private void WriteCatalog(IReadOnlyList<ProductCatalogItem> catalogPage)
    {
        _output.WriteLine();
        _output.WriteLine($"=== Каталог, страница ({catalogPage.Count} поз.) ===");

        foreach (ProductCatalogItem item in catalogPage)
        {
            _output.WriteLine(
                $"[{item.Id}] {item.Name} | {item.CategoryName} | {item.SupplierName} | " +
                $"{FormatMoney(item.Price)} (с НДС {FormatMoney(item.PriceWithTax)}) | " +
                $"{item.StockStatus} | {(item.IsActive ? "активен" : "неактивен")}");
        }
    }

    private void WriteCategories(IReadOnlyList<CategoryStockReport> categories)
    {
        _output.WriteLine();
        _output.WriteLine("=== Отчёт по категориям ===");

        foreach (CategoryStockReport category in categories)
        {
            _output.WriteLine(
                $"{category.CategoryName}: товаров — {category.ProductCount}, " +
                $"активных — {category.ActiveProductCount}, в наличии — {category.InStockProductCount}, " +
                $"остаток — {category.TotalStockQuantity}, запасы — {FormatMoney(category.TotalStockValue)}, " +
                $"средняя цена — {FormatNullableMoney(category.AveragePrice)}, " +
                $"мин/макс — {FormatNullableMoney(category.MinPrice)} / {FormatNullableMoney(category.MaxPrice)}.");
        }
    }

    private void WriteTopSellingProducts(IReadOnlyList<ProductSalesReport> topSellingProducts)
    {
        _output.WriteLine();
        _output.WriteLine("=== Топ-5 товаров по продажам ===");

        for (int index = 0; index < topSellingProducts.Count; index++)
        {
            ProductSalesReport product = topSellingProducts[index];
            _output.WriteLine(
                $"{index + 1}. {product.ProductName}: продано {product.TotalQuantity} шт. " +
                $"в {product.OrdersCount} зак., выручка — {FormatMoney(product.Revenue)}.");
        }
    }

    private static string FormatMoney(decimal value) =>
        value.ToString("N2", RussianCulture) + " ₽";

    private static string FormatNullableMoney(decimal? value) =>
        value.HasValue ? FormatMoney(value.Value) : "—";
}
