using System.Text;

namespace DiamondApp;

/// <summary>
/// Формирует и выводит полый ромб (диамант) из символов.
/// </summary>
public static class DiamondPrinter
{
    private const char DiamondSymbol = 'X';

    /// <summary>
    /// Выводит полый ромб, длина каждой диагонали которого равна <paramref name="diagonalLength"/>.
    /// </summary>
    /// <param name="diagonalLength">Положительное нечётное число — длина диагонали.</param>
    /// <param name="output">Поток вывода. Если не задан, используется <see cref="Console.Out"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Значение <paramref name="diagonalLength"/> не является положительным нечётным числом.
    /// </exception>
    public static void Print(int diagonalLength, TextWriter? output = null)
    {
        output ??= Console.Out;

        foreach (string line in BuildLines(diagonalLength))
        {
            output.WriteLine(line);
        }
    }

    /// <summary>
    /// Строит строки ромба без завершающих пробелов.
    /// </summary>
    /// <param name="diagonalLength">Положительное нечётное число — длина диагонали.</param>
    /// <returns>Строки ромба сверху вниз.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Значение <paramref name="diagonalLength"/> не является положительным нечётным числом.
    /// </exception>
    public static IReadOnlyList<string> BuildLines(int diagonalLength)
    {
        if (diagonalLength < 1 || diagonalLength % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(diagonalLength),
                diagonalLength,
                "Длина диагонали должна быть положительным нечётным числом.");
        }

        int center = diagonalLength / 2;
        var lines = new List<string>(diagonalLength);

        for (int row = 0; row < diagonalLength; row++)
        {
            int leadingSpaces = Math.Abs(center - row);

            // Верхняя и нижняя вершины ромба состоят из одного символа.
            if (leadingSpaces == center)
            {
                lines.Add(new string(' ', leadingSpaces) + DiamondSymbol);
                continue;
            }

            int innerSpaces = diagonalLength - (leadingSpaces * 2) - 2;
            var line = new StringBuilder(diagonalLength)
                .Append(' ', leadingSpaces)
                .Append(DiamondSymbol)
                .Append(' ', innerSpaces)
                .Append(DiamondSymbol);

            lines.Add(line.ToString());
        }

        return lines;
    }
}
