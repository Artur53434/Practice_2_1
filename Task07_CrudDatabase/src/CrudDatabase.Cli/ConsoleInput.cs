using System.Globalization;

namespace CrudDatabase.Cli;

/// <summary>
/// Чтение и валидация ввода пользователя.
/// </summary>
internal static class ConsoleInput
{
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>
    /// Читает непустую строку.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="maxLength">Максимальная длина строки.</param>
    /// <returns>Введённая строка без пробелов по краям.</returns>
    public static string ReadRequiredString(string prompt, int maxLength = 200)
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
    /// Читает неотрицательное число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Неотрицательное число.</returns>
    public static decimal ReadNonNegativeDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (TryParseDecimal(input, out decimal value) && value >= 0m)
            {
                return value;
            }

            Console.WriteLine("Ошибка: требуется неотрицательное число (например, 199,90).");
        }
    }

    /// <summary>
    /// Читает неотрицательное целое число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Неотрицательное целое число.</returns>
    public static int ReadNonNegativeInt32(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Ошибка: требуется целое неотрицательное число.");
        }
    }

    /// <summary>
    /// Читает положительное целое число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Положительное целое число.</returns>
    public static int ReadPositiveInt32(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value > 0)
            {
                return value;
            }

            Console.WriteLine("Ошибка: требуется положительное целое число.");
        }
    }

    /// <summary>
    /// Читает подтверждение действия.
    /// </summary>
    /// <param name="prompt">Текст вопроса.</param>
    /// <returns><see langword="true"/>, если пользователь подтвердил действие.</returns>
    public static bool ReadConfirmation(string prompt)
    {
        Console.Write($"{prompt} (y/n): ");
        string? answer = Console.ReadLine()?.Trim();

        return answer is not null
            && (answer.Equals("y", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("yes", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("д", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("да", StringComparison.OrdinalIgnoreCase));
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
