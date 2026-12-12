using System.Globalization;

namespace ProductsApp;

/// <summary>
/// Товар с информацией о производителе, цене и сроке годности.
/// </summary>
public sealed class Product
{
    /// <summary>Максимально допустимый срок годности в днях.</summary>
    public const int MaxShelfLifeDays = 3650;

    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>
    /// Создаёт товар.
    /// </summary>
    /// <param name="name">Наименование товара.</param>
    /// <param name="manufacturer">Производитель.</param>
    /// <param name="price">Цена в рублях; должна быть больше нуля.</param>
    /// <param name="shelfLifeDays">Срок годности в днях.</param>
    /// <param name="productionDate">Дата производства.</param>
    /// <exception cref="ArgumentException">Нарушено одно из бизнес-правил.</exception>
    public Product(
        string name,
        string manufacturer,
        decimal price,
        int shelfLifeDays,
        DateOnly productionDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Наименование товара не может быть пустым.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(manufacturer))
        {
            throw new ArgumentException("Производитель не может быть пустым.", nameof(manufacturer));
        }

        if (price <= 0m)
        {
            throw new ArgumentException("Цена товара должна быть больше нуля.", nameof(price));
        }

        if (shelfLifeDays is < 1 or > MaxShelfLifeDays)
        {
            throw new ArgumentException(
                $"Срок годности должен быть от 1 до {MaxShelfLifeDays} дней.",
                nameof(shelfLifeDays));
        }

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (productionDate == default || productionDate > today)
        {
            throw new ArgumentException(
                "Дата производства не может быть в будущем.",
                nameof(productionDate));
        }

        Name = name.Trim();
        Manufacturer = manufacturer.Trim();
        Price = price;
        ShelfLifeDays = shelfLifeDays;
        ProductionDate = productionDate;
    }

    /// <summary>Наименование товара.</summary>
    public string Name { get; }

    /// <summary>Производитель товара.</summary>
    public string Manufacturer { get; }

    /// <summary>Цена товара в рублях.</summary>
    public decimal Price { get; }

    /// <summary>Срок годности в днях.</summary>
    public int ShelfLifeDays { get; }

    /// <summary>Дата производства.</summary>
    public DateOnly ProductionDate { get; }

    /// <summary>Дата, до которой товар годен.</summary>
    public DateOnly ExpirationDate => ProductionDate.AddDays(ShelfLifeDays);

    /// <summary>
    /// Проверяет, истёк ли срок годности на указанную дату.
    /// </summary>
    /// <param name="date">Проверяемая дата.</param>
    /// <returns><see langword="true"/>, если срок годности истёк.</returns>
    public bool IsExpired(DateOnly date) => ExpirationDate < date;

    /// <summary>
    /// Возвращает читаемое представление товара.
    /// </summary>
    /// <returns>Строка со всеми атрибутами товара.</returns>
    public override string ToString() =>
        string.Create(
            RussianCulture,
            $"{Name} | производитель: {Manufacturer} | цена: {Price:N2} ₽ | " +
            $"произведён: {ProductionDate:dd.MM.yyyy} | срок годности: {ShelfLifeDays} дн. | " +
            $"годен до: {ExpirationDate:dd.MM.yyyy}");
}
