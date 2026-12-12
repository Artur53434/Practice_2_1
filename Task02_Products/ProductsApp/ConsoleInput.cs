using System.Globalization;

namespace ProductsApp;

/// <summary>
/// Вспомогательные методы чтения и валидации пользовательского ввода.
/// </summary>
internal static class ConsoleInput
{
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>
    /// Читает непустую строку, повторяя запрос при некорректном вводе.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="maxLength">Максимальная допустимая длина строки.</param>
    /// <returns>Введённая строка без пробелов по краям.</returns>
    public static string ReadRequiredString(string prompt, int maxLength = 100)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Ошибка: значение не может быть пустым.");
                continue;
            }

            if (value.Length > maxLength)
            {
                Console.WriteLine($"Ошибка: длина не должна превышать {maxLength} символов.");
                continue;
            }

            return value;
        }
    }

    /// <summary>
    /// Читает строку; пустой ввод возвращает <see langword="null"/>.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="maxLength">Максимальная допустимая длина строки.</param>
    /// <returns>Введённая строка или <see langword="null"/> при пустом вводе.</returns>
    public static string? ReadOptionalString(string prompt, int maxLength = 100)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            if (value.Length > maxLength)
            {
                Console.WriteLine($"Ошибка: длина не должна превышать {maxLength} символов.");
                continue;
            }

            return value;
        }
    }

    /// <summary>
    /// Читает положительное число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Положительное число.</returns>
    public static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (TryParseDecimal(input, out decimal value) && value > 0m)
            {
                return value;
            }

            Console.WriteLine("Ошибка: требуется положительное число (например, 199,90).");
        }
    }

    /// <summary>
    /// Читает целое число из заданного диапазона.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="min">Минимальное значение включительно.</param>
    /// <param name="max">Максимальное значение включительно.</param>
    /// <returns>Целое число из диапазона.</returns>
    public static int ReadInt32(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min
                && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Ошибка: требуется целое число от {min} до {max}.");
        }
    }

    /// <summary>
    /// Читает дату в формате <c>дд.ММ.гггг</c>; дата не может быть в будущем.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Дата производства.</returns>
    public static DateOnly ReadProductionDate(string prompt)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (DateOnly.TryParseExact(input, "dd.MM.yyyy", RussianCulture, DateTimeStyles.None, out DateOnly date)
                && date <= today)
            {
                return date;
            }

            Console.WriteLine("Ошибка: введите существующую дату в формате дд.ММ.гггг, не позднее сегодняшней.");
        }
    }

    private static bool TryParseDecimal(string? input, out decimal value)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            value = 0m;
            return false;
        }

        return decimal.TryParse(input, NumberStyles.Number, RussianCulture, out value)
            || decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}
