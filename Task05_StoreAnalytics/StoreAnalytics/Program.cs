using System.Globalization;
using System.Text;
using StoreAnalytics.Data;
using StoreAnalytics.Models;
using StoreAnalytics.Presentation;
using StoreAnalytics.Services;

namespace StoreAnalytics;

/// <summary>
/// Точка входа приложения «Аналитика интернет-магазина».
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        IReadOnlyList<Category> categories = TestDataFactory.CreateCategories();
        IReadOnlyList<Supplier> suppliers = TestDataFactory.CreateSuppliers();
        IReadOnlyList<Product> products = TestDataFactory.CreateProducts();
        IReadOnlyList<Order> orders = TestDataFactory.CreateOrders();

        StoreAnalyticsReport report = StoreAnalyticsService.BuildReport(
            categories,
            suppliers,
            products,
            orders,
            minPrice: 100m,
            maxPrice: 3000m,
            categoryId: null,
            searchText: null,
            pageNumber: 1,
            pageSize: 5);

        var writer = new ConsoleReportWriter();
        writer.Write(report);

        IReadOnlyList<PriceRangeGroup> priceRanges =
            StoreAnalyticsService.BuildPriceRangeBreakdown(categories, products);
        writer.WritePriceRanges(priceRanges);

        Console.WriteLine();
        DeferredExecutionDemo.Run();
    }
}
