namespace ProductsApp;

/// <summary>
/// Каталог товаров: хранит список и умеет выводить его в заданный поток.
/// </summary>
public sealed class ProductCatalog
{
    private readonly List<Product> _products = [];

    /// <summary>Товары каталога в порядке добавления.</summary>
    public IReadOnlyList<Product> Products => _products;

    /// <summary>
    /// Добавляет товар в каталог.
    /// </summary>
    /// <param name="product">Добавляемый товар.</param>
    /// <exception cref="ArgumentNullException">Товар равен <see langword="null"/>.</exception>
    public void Add(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _products.Add(product);
    }

    /// <summary>
    /// Выводит каталог в указанный поток.
    /// </summary>
    /// <param name="output">Поток вывода. Если не задан, используется <see cref="Console.Out"/>.</param>
    public void PrintTo(TextWriter? output = null)
    {
        output ??= Console.Out;

        if (_products.Count == 0)
        {
            output.WriteLine("Каталог пуст.");
            return;
        }

        output.WriteLine($"Товары в каталоге ({_products.Count}):");
        for (int index = 0; index < _products.Count; index++)
        {
            output.WriteLine($"{index + 1,3}. {_products[index]}");
        }
    }
}
