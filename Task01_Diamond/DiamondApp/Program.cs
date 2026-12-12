using System.Globalization;
using System.Text;

namespace DiamondApp;

/// <summary>
/// Точка входа консольного приложения.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Ромб из символов X.");
        Console.WriteLine("Длина диагонали должна быть положительным нечётным числом.");
        Console.WriteLine();

        while (true)
        {
            Console.Write("Введите N (пустая строка — выход): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int diagonalLength))
            {
                Console.WriteLine("Ошибка: требуется целое число.");
                Console.WriteLine();
                continue;
            }

            try
            {
                DiamondPrinter.Print(diagonalLength);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }

            Console.WriteLine();
        }
    }
}
