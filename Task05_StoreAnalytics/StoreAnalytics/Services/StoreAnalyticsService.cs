using System.Diagnostics;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services;

/// <summary>
/// Формирует аналитические отчёты интернет-магазина средствами LINQ.
/// </summary>
public static class StoreAnalyticsService
{
    private const decimal VatMultiplier = 1.2m;
    private const decimal PriceRangeStep = 500m;
    private const string UnknownCategory = "Неизвестная категория";
    private const string NoSupplier = "Не указан";

    /// <summary>
    /// Строит итоговый отчёт по каталогу, остаткам и продажам.
    /// </summary>
    /// <param name="categories">Категории товаров.</param>
    /// <param name="suppliers">Поставщики.</param>
    /// <param name="products">Товары.</param>
    /// <param name="orders">Заказы.</param>
    /// <param name="minPrice">Минимальная цена каталога или <see langword="null"/>.</param>
    /// <param name="maxPrice">Максимальная цена каталога или <see langword="null"/>.</param>
    /// <param name="categoryId">Идентификатор категории или <see langword="null"/>.</param>
    /// <param name="searchText">Фрагмент названия товара или <see langword="null"/>.</param>
    /// <param name="pageNumber">Номер страницы каталога, начиная с 1.</param>
    /// <param name="pageSize">Размер страницы каталога.</param>
    /// <returns>Сформированный отчёт.</returns>
    /// <exception cref="ArgumentNullException">Любая входная последовательность равна <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Номер страницы или размер страницы меньше 1.</exception>
    /// <exception cref="ArgumentException">
    /// Минимальная цена больше максимальной либо данные содержат некорректные товары или строки заказов.
    /// </exception>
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
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(orders);

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), pageNumber, "Номер страницы должен быть не меньше 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, "Размер страницы должен быть не меньше 1.");
        }

        if (minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
        {
            throw new ArgumentException("Минимальная цена не может быть больше максимальной.", nameof(minPrice));
        }

        // Материализация оправдана: каждая коллекция используется в нескольких запросах.
        List<Category> categoryList = categories.ToList();
        List<Supplier> supplierList = suppliers.ToList();
        List<Product> productList = products.ToList();
        List<Order> orderList = orders.ToList();

        ValidateProducts(productList);
        ValidateOrders(orderList);

        // Динамический запрос строится отложенно: фильтры только добавляются,
        // выполнение произойдёт при материализации страницы каталога.
        IEnumerable<Product> filteredProducts = productList;
        filteredProducts = filteredProducts.Where(static product => product.IsActive);

        if (minPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string search = searchText.Trim();
            filteredProducts = filteredProducts.Where(
                product => product.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        filteredProducts = filteredProducts.Where(static product => product.StockQuantity > 0);

        // Query syntax выбран для наглядности левых соединений:
        // DefaultIfEmpty() сохраняет товары без категории и без поставщика.
        var catalogQuery =
            from product in filteredProducts
            join category in categoryList on product.CategoryId equals category.Id into categoryGroup
            from category in categoryGroup.DefaultIfEmpty()
            join supplier in supplierList on product.SupplierId equals (int?)supplier.Id into supplierGroup
            from supplier in supplierGroup.DefaultIfEmpty()
            select new ProductCatalogItem(
                product.Id,
                product.Name,
                category is null ? UnknownCategory : category.Name,
                supplier is null ? NoSupplier : supplier.Name,
                product.Price,
                RoundPriceWithVat(product.Price),
                GetStockStatus(product.StockQuantity),
                product.IsActive);

        // OrderBy обязателен до Skip/Take: без детерминированного порядка страницы
        // могут пересекаться и терять строки. ThenBy(Id) разрешает ничьи при равных
        // цене и названии (в данных есть два «Подарочных набора» с ценой 1200 ₽).
        List<ProductCatalogItem> catalogPage = catalogQuery
            .OrderBy(static item => item.Price)
            .ThenBy(static item => item.Name, StringComparer.Ordinal)
            .ThenBy(static item => item.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // ToList() до фильтров, сортировки и пагинации был бы менее эффективен:
        // в память попали бы все товары, а фильтрация и Skip/Take выполнялись бы
        // уже над материализованным списком без возможности оптимизации провайдером.

        List<CategoryStockReport> categoryReports = categoryList
            .GroupJoin(
                productList,
                static category => category.Id,
                static product => product.CategoryId,
                static (category, categoryProducts) => CreateCategoryStockReport(category, categoryProducts))
            .OrderBy(static report => report.CategoryName, StringComparer.Ordinal)
            .ToList();

        // SelectMany разворачивает каждый заказ в его строки: Select вернул бы
        // коллекцию коллекций, а для аналитики нужен единый поток строк заказов.
        var salesLines = orderList.SelectMany(
            static order => order.Items,
            static (order, item) => new
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                ProductId = item.ProductId,
                item.Quantity,
                item.UnitPrice,
                LineTotal = item.Quantity * item.UnitPrice,
            });

        // Обычный Join отбрасывает товары, которых нет в заказах (например, «Салфетки»),
        // поэтому они не попадают в рейтинг продаж.
        List<ProductSalesReport> topSellingProducts = salesLines
            .Join(
                productList,
                static line => line.ProductId,
                static product => product.Id,
                static (line, product) => new { Line = line, Product = product })
            .GroupBy(static pair => new { pair.Product.Id, pair.Product.Name })
            .Select(static group => new ProductSalesReport(
                group.Key.Id,
                group.Key.Name,
                group.Sum(static pair => pair.Line.Quantity),
                // Distinct() нужен, если товар встречается в заказе несколькими строками:
                // иначе один заказ был бы посчитан несколько раз.
                group.Select(static pair => pair.Line.OrderId).Distinct().Count(),
                group.Sum(static pair => pair.Line.LineTotal)))
            .OrderByDescending(static report => report.Revenue)
            .ThenByDescending(static report => report.TotalQuantity)
            .ThenBy(static report => report.ProductName, StringComparer.Ordinal)
            .ThenBy(static report => report.ProductId)
            .Take(5)
            .ToList();

        int totalProducts = productList.Count;
        int activeProducts = productList.Count(static product => product.IsActive);
        int outOfStockProducts = productList.Count(static product => product.StockQuantity == 0);
        decimal totalStockValue = productList.Sum(static product => product.Price * product.StockQuantity);
        decimal? averageActiveProductPrice = productList
            .Where(static product => product.IsActive)
            .Select(static product => (decimal?)product.Price)
            .Average();

        // Any() → true: товары с нулевым остатком есть («Яблоки», «Попкорн», «Салфетки»).
        bool hasOutOfStockProducts = productList.Any(static product => product.StockQuantity == 0);

        // All() → true: все цены в наборе неотрицательны.
        bool allPricesAreValid = productList.All(static product => product.Price >= 0m);

        // FirstOrDefault() → «Проектор» (120 000 ₽): первый товар дороже 100 000 ₽.
        Product? mostExpensiveProduct = productList.FirstOrDefault(static product => product.Price > 100_000m);

        // Single() → «Книги»: идентификатор категории уникален.
        Category categoryById = categoryList.Single(static category => category.Id == 4);

        Debug.WriteLine(
            $"Any(out of stock) = {hasOutOfStockProducts}; " +
            $"All(prices >= 0) = {allPricesAreValid}; " +
            $"FirstOrDefault(price > 100000) = {mostExpensiveProduct?.Name ?? "нет"}; " +
            $"Single(category Id = 4) = {categoryById.Name}.");

        return new StoreAnalyticsReport(
            totalProducts,
            activeProducts,
            outOfStockProducts,
            totalStockValue,
            averageActiveProductPrice,
            catalogPage,
            categoryReports,
            topSellingProducts);
    }

    /// <summary>
    /// Строит дополнительную группировку товаров по категории и ценовому диапазону с шагом 500 ₽.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="products">Товары.</param>
    /// <returns>Группы по составному ключу, отсортированные по категории и нижней границе.</returns>
    /// <exception cref="ArgumentNullException">Любая последовательность равна <see langword="null"/>.</exception>
    public static IReadOnlyList<PriceRangeGroup> BuildPriceRangeBreakdown(
        IEnumerable<Category> categories,
        IEnumerable<Product> products)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(products);

        Dictionary<int, string> categoryNames = categories.ToDictionary(
            static category => category.Id,
            static category => category.Name);

        return products
            .GroupBy(product => new
            {
                product.CategoryId,
                LowerBound = decimal.Floor(product.Price / PriceRangeStep) * PriceRangeStep,
            })
            .Select(group => new PriceRangeGroup(
                categoryNames.GetValueOrDefault(group.Key.CategoryId, UnknownCategory),
                group.Key.LowerBound,
                group.Key.LowerBound + PriceRangeStep,
                group.Count(),
                group.Sum(static product => product.Price * product.StockQuantity)))
            .OrderBy(static group => group.CategoryName, StringComparer.Ordinal)
            .ThenBy(static group => group.LowerBound)
            .ToList();
    }

    private static CategoryStockReport CreateCategoryStockReport(
        Category category,
        IEnumerable<Product> categoryProducts)
    {
        List<Product> products = categoryProducts.ToList();

        return new CategoryStockReport(
            category.Name,
            products.Count,
            products.Count(static product => product.IsActive),
            products.Count(static product => product.StockQuantity > 0),
            products.Sum(static product => product.StockQuantity),
            products.Sum(static product => product.Price * product.StockQuantity),
            products.Select(static product => (decimal?)product.Price).Average(),
            products.Select(static product => (decimal?)product.Price).Min(),
            products.Select(static product => (decimal?)product.Price).Max());
    }

    private static decimal RoundPriceWithVat(decimal price) =>
        decimal.Round(price * VatMultiplier, 2, MidpointRounding.AwayFromZero);

    private static string GetStockStatus(int stockQuantity) => stockQuantity switch
    {
        <= 0 => "Нет в наличии",
        <= 5 => "Мало осталось",
        _ => "В наличии",
    };

    private static void ValidateProducts(IEnumerable<Product> products)
    {
        foreach (Product product in products)
        {
            if (product is null)
            {
                throw new ArgumentException("Товар не может быть null.", nameof(products));
            }

            if (product.Price < 0m)
            {
                throw new ArgumentException(
                    $"Товар «{product.Name}» имеет отрицательную цену.",
                    nameof(products));
            }

            if (product.StockQuantity < 0)
            {
                throw new ArgumentException(
                    $"Товар «{product.Name}» имеет отрицательный остаток.",
                    nameof(products));
            }
        }
    }

    private static void ValidateOrders(IEnumerable<Order> orders)
    {
        foreach (Order order in orders)
        {
            if (order is null)
            {
                throw new ArgumentException("Заказ не может быть null.", nameof(orders));
            }

            if (order.Items is null)
            {
                throw new ArgumentException(
                    $"Заказ #{order.Id} не содержит коллекции строк.",
                    nameof(orders));
            }

            foreach (OrderItem item in order.Items)
            {
                if (item is null)
                {
                    throw new ArgumentException(
                        $"Заказ #{order.Id} содержит пустую строку.",
                        nameof(orders));
                }

                if (item.Quantity <= 0 || item.UnitPrice < 0m)
                {
                    throw new ArgumentException(
                        $"Заказ #{order.Id} содержит некорректную строку товара #{item.ProductId}: " +
                        "количество должно быть положительным, цена — неотрицательной.",
                        nameof(orders));
                }
            }
        }
    }
}
