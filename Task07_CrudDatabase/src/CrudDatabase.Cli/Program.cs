using System.Globalization;
using System.Text;
using CrudDatabase.AdoNet;
using CrudDatabase.Cli.Configuration;
using CrudDatabase.Cli.Data;
using CrudDatabase.Domain;
using Microsoft.Extensions.Configuration;

namespace CrudDatabase.Cli;

/// <summary>
/// Консольная утилита CRUD для таблицы товаров.
/// </summary>
internal static class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        if (args.Contains("--help", StringComparer.OrdinalIgnoreCase))
        {
            PrintUsage();
            return;
        }

        try
        {
            AppSettings settings = LoadSettings();
            string connectionString = settings.ConnectionStrings.CrudDatabase;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "В appsettings.json не задана строка подключения ConnectionStrings:CrudDatabase.");
            }

            string providerName = GetProviderOverride(args) ?? settings.DataAccess.Provider;
            DataAccessProvider provider = ProductRepositoryFactory.ParseProvider(providerName);

            var initializer = new SqlServerDatabaseInitializer(connectionString);
            await initializer.InitializeAsync();

            IProductRepository repository = ProductRepositoryFactory.Create(provider, connectionString);

            Console.WriteLine("CRUD-утилита товаров");
            Console.WriteLine($"Провайдер: {provider}.");
            Console.WriteLine($"База данных: {initializer.DatabaseName}.");
            Console.WriteLine();

            await RunMenuAsync(repository);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Критическая ошибка: {exception.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static async Task RunMenuAsync(IProductRepository repository)
    {
        while (true)
        {
            Console.WriteLine("1 — показать все товары");
            Console.WriteLine("2 — найти товар по Id");
            Console.WriteLine("3 — создать товар");
            Console.WriteLine("4 — изменить товар");
            Console.WriteLine("5 — удалить товар");
            Console.WriteLine("0 — выход");
            Console.Write("Выберите пункт: ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    await ExecuteAsync(() => ShowAllAsync(repository));
                    break;
                case "2":
                    await ExecuteAsync(() => ShowByIdAsync(repository));
                    break;
                case "3":
                    await ExecuteAsync(() => CreateAsync(repository));
                    break;
                case "4":
                    await ExecuteAsync(() => UpdateAsync(repository));
                    break;
                case "5":
                    await ExecuteAsync(() => DeleteAsync(repository));
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static async Task ShowAllAsync(IProductRepository repository)
    {
        IReadOnlyList<Product> products = await repository.GetAllAsync();
        ProductTableWriter.Write(products);
    }

    private static async Task ShowByIdAsync(IProductRepository repository)
    {
        int id = ConsoleInput.ReadPositiveInt32("Id товара: ");
        Product? product = await repository.GetByIdAsync(id);

        Console.WriteLine(product is null ? $"Товар #{id} не найден." : product.ToString());
    }

    private static async Task CreateAsync(IProductRepository repository)
    {
        string name = ConsoleInput.ReadRequiredString(
            "Наименование: ",
            Product.NameMaxLength);
        decimal price = ConsoleInput.ReadNonNegativeDecimal("Цена, ₽: ");
        int stockQuantity = ConsoleInput.ReadNonNegativeInt32("Остаток: ");

        var product = new Product
        {
            Name = name,
            Price = price,
            StockQuantity = stockQuantity,
        };

        int id = await repository.CreateAsync(product);
        Console.WriteLine($"Создан товар #{id}.");
    }

    private static async Task UpdateAsync(IProductRepository repository)
    {
        int id = ConsoleInput.ReadPositiveInt32("Id товара: ");
        Product? product = await repository.GetByIdAsync(id);

        if (product is null)
        {
            Console.WriteLine($"Товар #{id} не найден.");
            return;
        }

        Console.WriteLine($"Текущее значение: {product}");
        product.Name = ConsoleInput.ReadRequiredString(
            "Новое наименование: ",
            Product.NameMaxLength);
        product.Price = ConsoleInput.ReadNonNegativeDecimal("Новая цена, ₽: ");
        product.StockQuantity = ConsoleInput.ReadNonNegativeInt32("Новый остаток: ");

        bool updated = await repository.UpdateAsync(product);
        Console.WriteLine(updated ? $"Товар #{id} обновлён." : $"Товар #{id} не найден.");
    }

    private static async Task DeleteAsync(IProductRepository repository)
    {
        int id = ConsoleInput.ReadPositiveInt32("Id товара: ");

        if (!ConsoleInput.ReadConfirmation($"Удалить товар #{id}?"))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        bool deleted = await repository.DeleteAsync(id);
        Console.WriteLine(deleted ? $"Товар #{id} удалён." : $"Товар #{id} не найден.");
    }

    private static async Task ExecuteAsync(Func<Task> operation)
    {
        try
        {
            await operation();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }

    private static AppSettings LoadSettings()
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        return configuration.Get<AppSettings>()
            ?? throw new InvalidOperationException("Не удалось прочитать настройки приложения.");
    }

    private static string? GetProviderOverride(IReadOnlyList<string> args)
    {
        for (int index = 0; index < args.Count - 1; index++)
        {
            if (args[index].Equals("--provider", StringComparison.OrdinalIgnoreCase))
            {
                return args[index + 1];
            }
        }

        return null;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Использование:");
        Console.WriteLine("  CrudDatabase.Cli [--provider AdoNet|EntityFramework]");
        Console.WriteLine();
        Console.WriteLine("Строка подключения и провайдер по умолчанию задаются в appsettings.json.");
        Console.WriteLine("Аргумент --provider переопределяет значение DataAccess:Provider из конфигурации.");
    }
}
