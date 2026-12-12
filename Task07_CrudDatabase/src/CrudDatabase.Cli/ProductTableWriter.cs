using CrudDatabase.Domain;

namespace CrudDatabase.Cli;

/// <summary>
/// Выводит товары в виде таблицы.
/// </summary>
internal static class ProductTableWriter
{
    /// <summary>
    /// Выводит список товаров.
    /// </summary>
    /// <param name="products">Товары для вывода.</param>
    public static void Write(IReadOnlyList<Product> products)
    {
        ArgumentNullException.ThrowIfNull(products);

        if (products.Count == 0)
        {
            Console.WriteLine("Товары не найдены.");
            return;
        }

        Console.WriteLine($"{"Id",4} | {"Наименование",-30} | {"Цена",12} | {"Остаток",10}");
        Console.WriteLine(new string('-', 66));

        foreach (Product product in products)
        {
            Console.WriteLine(
                $"{product.Id,4} | {product.Name,-30} | {product.Price,12:N2} | {product.StockQuantity,10}");
        }
    }
}
