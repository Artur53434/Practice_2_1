namespace CrudDatabase.Domain;

/// <summary>
/// Товар — основная сущность демонстрационной базы данных.
/// </summary>
public sealed class Product
{
    /// <summary>Максимальная длина наименования.</summary>
    public const int NameMaxLength = 200;

    /// <summary>Идентификатор товара.</summary>
    public int Id { get; set; }

    /// <summary>Наименование товара.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Цена товара.</summary>
    public decimal Price { get; set; }

    /// <summary>Остаток на складе.</summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// Проверяет инварианты товара перед сохранением.
    /// </summary>
    /// <exception cref="ArgumentException">Нарушено одно из бизнес-правил.</exception>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new ArgumentException("Наименование товара не может быть пустым.", nameof(Name));
        }

        if (Name.Length > NameMaxLength)
        {
            throw new ArgumentException(
                $"Наименование товара не должно превышать {NameMaxLength} символов.",
                nameof(Name));
        }

        if (Price < 0m)
        {
            throw new ArgumentException("Цена товара не может быть отрицательной.", nameof(Price));
        }

        if (StockQuantity < 0)
        {
            throw new ArgumentException("Остаток товара не может быть отрицательным.", nameof(StockQuantity));
        }
    }

    /// <summary>
    /// Возвращает читаемое представление товара.
    /// </summary>
    /// <returns>Строка с идентификатором, названием, ценой и остатком.</returns>
    public override string ToString() =>
        $"#{Id} {Name} — {Price:N2} ₽, остаток: {StockQuantity}";
}
