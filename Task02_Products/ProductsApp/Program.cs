using System.Globalization;
using System.Text;

namespace ProductsApp;

/// <summary>
/// Точка входа приложения «Товароведение — продукты».
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("ru-RU");

        Console.WriteLine("Учёт товаров");
        Console.WriteLine("Введите данные товаров. Пустое наименование завершает ввод.");
        Console.WriteLine();

        var catalog = new ProductCatalog();

        while (true)
        {
            string? name = ConsoleInput.ReadOptionalString("Наименование (пусто — завершить): ");
            if (name is null)
            {
                break;
            }

            string manufacturer = ConsoleInput.ReadRequiredString("Производитель: ");
            decimal price = ConsoleInput.ReadPositiveDecimal("Цена, ₽: ");
            int shelfLifeDays = ConsoleInput.ReadInt32(
                $"Срок годности, дней (1–{Product.MaxShelfLifeDays}): ",
                min: 1,
                max: Product.MaxShelfLifeDays);
            DateOnly productionDate = ConsoleInput.ReadProductionDate("Дата производства (дд.ММ.гггг): ");

            try
            {
                catalog.Add(new Product(name, manufacturer, price, shelfLifeDays, productionDate));
                Console.WriteLine("Товар добавлен.");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        catalog.PrintTo();
    }
}
