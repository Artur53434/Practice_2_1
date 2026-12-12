using StoreAnalytics.Data;
using StoreAnalytics.Models;

namespace StoreAnalytics.Presentation;

/// <summary>
/// Демонстрирует отложенное выполнение LINQ, материализацию и различия
/// между <see cref="IEnumerable{T}"/> и <see cref="IQueryable{T}"/>.
/// </summary>
public static class DeferredExecutionDemo
{
    /// <summary>
    /// Запускает демонстрацию.
    /// </summary>
    /// <param name="output">Поток вывода. Если не задан, используется <see cref="Console.Out"/>.</param>
    public static void Run(TextWriter? output = null)
    {
        output ??= Console.Out;

        List<Product> products = TestDataFactory.CreateProducts().ToList();

        // Запрос не выполняется в момент объявления: он выполнится при обходе.
        IEnumerable<Product> activeProductsQuery = products.Where(static product => product.IsActive);
        output.WriteLine($"=== Отложенное выполнение ===");
        output.WriteLine($"Активных товаров до изменения списка: {activeProductsQuery.Count()}.");

        products.Add(new Product(
            100, "Тестовый товар", 1, 1, 100m, 10, true, new DateTime(2026, 1, 1)));
        output.WriteLine(
            $"После добавления товара: {activeProductsQuery.Count()} — запрос выполнился повторно.");

        // ToList() создаёт независимый снимок данных на момент вызова.
        List<Product> snapshot = activeProductsQuery.ToList();
        products.Add(new Product(
            101, "Ещё один товар", 1, 1, 200m, 10, true, new DateTime(2026, 1, 2)));
        output.WriteLine(
            $"Снимок после ToList(): {snapshot.Count}; текущий запрос: {activeProductsQuery.Count()}.");

        // AsQueryable() над List<T> использует провайдер EnumerableQuery:
        // строится дерево выражений, но оно не транслируется в SQL и выполняется в памяти.
        IQueryable<Product> queryable = products.AsQueryable();
        IQueryable<string> affordableNames = queryable
            .Where(static product => product.Price < 1000m)
            .Select(static product => product.Name);

        output.WriteLine();
        output.WriteLine("=== IEnumerable<T>, IQueryable<T>, AsEnumerable(), AsQueryable() ===");
        output.WriteLine($"Провайдер IQueryable: {queryable.Provider.GetType().Name}.");
        output.WriteLine($"Дерево выражений: {affordableNames.Expression}");
        output.WriteLine($"Результат IQueryable: {string.Join(", ", affordableNames)}.");

        // AsEnumerable() переключает дальнейшую обработку на обычные делегаты в памяти.
        // Это полезно, если провайдер не умеет транслировать какой-либо метод.
        IEnumerable<string> inMemoryNames = affordableNames
            .AsEnumerable()
            .Where(static name => name.Length > 0);

        output.WriteLine($"Результат после AsEnumerable(): {string.Join(", ", inMemoryNames)}.");
        output.WriteLine(
            "AsQueryable() не переносит вычисления в базу: над списком в памяти " +
            "выражение всё равно исполняется процессом.");
    }
}
