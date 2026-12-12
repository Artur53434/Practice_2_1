using System.Globalization;
using System.Text;
using ApiIntegrationApp.Models;
using ApiIntegrationApp.Services;

namespace ApiIntegrationApp;

/// <summary>
/// Консольная утилита для работы с API ЦБ РФ и dummy.restapiexample.com.
/// </summary>
internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        // XML ЦБ РФ объявлен в windows-1251; регистрируем провайдер кодовых страниц.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        using var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30),
        };

        // Публичный API ожидает заголовок User-Agent, похожий на браузерный.
        httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
            "User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) ApiIntegrationApp/1.0");

        try
        {
            if (args.Length == 0)
            {
                PrintUsage();
                return 1;
            }

            switch (args[0].ToLowerInvariant())
            {
                case "cbr":
                    await RunCbrAsync(httpClient, args);
                    return 0;
                case "employees":
                    await RunEmployeesAsync(httpClient, args);
                    return 0;
                default:
                    PrintUsage();
                    return 1;
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Console.Error.WriteLine($"Ошибка: {exception.Message}");
            return 1;
        }
    }

    private static async Task RunCbrAsync(HttpClient httpClient, IReadOnlyList<string> args)
    {
        DateOnly date = args.Count > 1
            ? ParseDate(args[1])
            : DateOnly.FromDateTime(DateTime.Today);

        var service = new CbrCurrencyService(httpClient);
        CbrDailyRates rates = await service.GetDailyRatesAsync(date);

        Console.WriteLine($"Курсы ЦБ РФ на {rates.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}:");
        Console.WriteLine($"{"Код",-5}{"Номинал",9}{"За 1 ед., ₽",15}  Название");

        foreach (CbrCurrency currency in rates.Currencies)
        {
            Console.WriteLine(
                $"{currency.CharCode,-5}{currency.Nominal,9}{currency.UnitRate,15:N4}  {currency.Name}");
        }

        CbrCurrency? usd = rates.Currencies.FirstOrDefault(
            static currency => currency.CharCode.Equals("USD", StringComparison.OrdinalIgnoreCase));

        if (usd is not null)
        {
            Console.WriteLine();
            Console.WriteLine($"USD: 1 = {usd.UnitRate:N4} ₽.");
        }
    }

    private static async Task RunEmployeesAsync(HttpClient httpClient, IReadOnlyList<string> args)
    {
        if (args.Count < 2)
        {
            PrintEmployeesUsage();
            return;
        }

        var service = new EmployeeApiService(httpClient);

        switch (args[1].ToLowerInvariant())
        {
            case "list":
                PrintEmployees(await service.GetEmployeesAsync());
                break;

            case "create":
                if (args.Count < 5)
                {
                    PrintEmployeesUsage();
                    return;
                }

                Employee created = await service.CreateEmployeeAsync(
                    args[2],
                    ParseDecimal(args[3]),
                    ParseAge(args[4]));

                Console.WriteLine(
                    $"Создан сотрудник #{created.Id}: {created.Name}, " +
                    $"зарплата {created.Salary:N2}, возраст {created.Age}.");
                break;

            case "demo":
                await RunEmployeesDemoAsync(service);
                break;

            default:
                PrintEmployeesUsage();
                break;
        }
    }

    private static async Task RunEmployeesDemoAsync(EmployeeApiService service)
    {
        string name = $"Test User {DateTimeOffset.UtcNow:yyyyMMddHHmmss}";
        Employee created = await service.CreateEmployeeAsync(name, salary: 50_000m, age: 30);

        Console.WriteLine($"Создан сотрудник #{created.Id}: {created.Name}.");
        Console.WriteLine();

        IReadOnlyList<Employee> employees = await service.GetEmployeesAsync();
        Console.WriteLine($"Всего сотрудников в API: {employees.Count}.");
        PrintEmployees(employees.Take(10).ToList());
    }

    private static void PrintEmployees(IReadOnlyList<Employee> employees)
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Список сотрудников пуст.");
            return;
        }

        Console.WriteLine($"{"Id",4} | {"Имя",-30} | {"Зарплата",12} | {"Возраст",7}");
        Console.WriteLine(new string('-', 64));

        foreach (Employee employee in employees)
        {
            Console.WriteLine(
                $"{employee.Id,4} | {employee.Name,-30} | {employee.Salary,12:N2} | {employee.Age,7}");
        }
    }

    private static DateOnly ParseDate(string value)
    {
        if (DateOnly.TryParseExact(
                value,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date)
            || DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
        {
            return date;
        }

        throw new ArgumentException(
            $"Не удалось разобрать дату «{value}». Используйте формат дд.ММ.гггг.",
            nameof(value));
    }

    private static decimal ParseDecimal(string value)
    {
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result)
            || decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("ru-RU"), out result))
        {
            return result;
        }

        throw new ArgumentException($"Не удалось разобрать число «{value}».", nameof(value));
    }

    private static int ParseAge(string value)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int age)
            && age is > 0 and < 150)
        {
            return age;
        }

        throw new ArgumentException($"Некорректный возраст «{value}».", nameof(value));
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Использование:");
        Console.WriteLine("  ApiIntegrationApp cbr [дд.ММ.гггг]");
        Console.WriteLine("      GET-запрос курсов ЦБ РФ на дату (по умолчанию — сегодня).");
        Console.WriteLine();
        Console.WriteLine("  ApiIntegrationApp employees list");
        Console.WriteLine("      GET-запрос списка сотрудников dummy.restapiexample.com.");
        Console.WriteLine();
        Console.WriteLine("  ApiIntegrationApp employees create <имя> <зарплата> <возраст>");
        Console.WriteLine("      POST-запрос создания сотрудника.");
        Console.WriteLine();
        Console.WriteLine("  ApiIntegrationApp employees demo");
        Console.WriteLine("      Создаёт сотрудника и выводит список сотрудников.");
        Console.WriteLine();
        Console.WriteLine("Примеры:");
        Console.WriteLine("  ApiIntegrationApp cbr 14.01.2025");
        Console.WriteLine("  ApiIntegrationApp employees demo");
    }

    private static void PrintEmployeesUsage()
    {
        Console.WriteLine("Использование:");
        Console.WriteLine("  ApiIntegrationApp employees list");
        Console.WriteLine("  ApiIntegrationApp employees create <имя> <зарплата> <возраст>");
        Console.WriteLine("  ApiIntegrationApp employees demo");
    }
}
