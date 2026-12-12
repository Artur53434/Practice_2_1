using System.Globalization;
using System.Text;

namespace SmartStackApp;

/// <summary>
/// Демонстрация возможностей класса <see cref="SmartStack{T}"/>.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        DemonstrateBasicOperations();
        DemonstrateRangeAndContains();
        DemonstrateConstructors();
        DemonstrateErrors();
    }

    private static void DemonstrateBasicOperations()
    {
        Console.WriteLine("1. Базовые операции");
        var stack = new SmartStack<int>();

        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        PrintStack(stack, "Стек после Push(1), Push(2), Push(3)");
        Console.WriteLine($"Peek(): {stack.Peek()}");
        Console.WriteLine($"Pop():  {stack.Pop()}");
        PrintStack(stack, "Стек после Pop()");
        Console.WriteLine();
    }

    private static void DemonstrateRangeAndContains()
    {
        Console.WriteLine("2. PushRange, Contains и индексатор");
        var stack = new SmartStack<int>(2);
        stack.PushRange([10, 20, 30]);

        PrintStack(stack, "Стек после PushRange([10, 20, 30])");
        Console.WriteLine($"Contains(20): {stack.Contains(20)}");
        Console.WriteLine($"Contains(99): {stack.Contains(99)}");
        Console.WriteLine($"Элемент на глубине 1: {stack[1]}");

        for (int index = 0; index < 5; index++)
        {
            stack.Push(index);
        }

        Console.WriteLine($"Ёмкость после пяти Push: {stack.Capacity}");
        Console.WriteLine();
    }

    private static void DemonstrateConstructors()
    {
        Console.WriteLine("3. Конструкторы");
        var fromCollection = new SmartStack<string>(["первый", "второй", "третий"]);
        PrintStack(fromCollection, "Стек из коллекции (вершина — последний элемент)");

        var withCapacity = new SmartStack<int>(10);
        Console.WriteLine($"Ёмкость SmartStack<int>(10): {withCapacity.Capacity}");
        Console.WriteLine();
    }

    private static void DemonstrateErrors()
    {
        Console.WriteLine("4. Обработка ошибок");
        var emptyStack = new SmartStack<int>();

        TryCatch(() => emptyStack.Pop(), "Pop из пустого стека");
        TryCatch(() => emptyStack.Peek(), "Peek из пустого стека");
        TryCatch(() => _ = emptyStack[0], "Обращение по индексу к пустому стеку");
    }

    private static void PrintStack<T>(SmartStack<T> stack, string title)
    {
        Console.WriteLine($"{title}: [{string.Join(", ", stack)}] (Count = {stack.Count}, Capacity = {stack.Capacity})");
    }

    private static void TryCatch(Action action, string title)
    {
        try
        {
            action();
            Console.WriteLine($"{title}: исключение не возникло.");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"{title}: InvalidOperationException — {exception.Message}");
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine($"{title}: ArgumentOutOfRangeException — {exception.Message}");
        }
    }
}
