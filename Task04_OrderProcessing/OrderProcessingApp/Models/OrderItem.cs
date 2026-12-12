namespace OrderProcessingApp.Models;

/// <summary>
/// Позиция заказа интернет-магазина.
/// </summary>
public sealed class OrderItem
{
    /// <summary>
    /// Создаёт позицию заказа.
    /// </summary>
    /// <param name="name">Наименование товара.</param>
    /// <param name="price">Цена за единицу.</param>
    /// <param name="quantity">Количество.</param>
    public OrderItem(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    /// <summary>Наименование товара.</summary>
    public string Name { get; }

    /// <summary>Цена за единицу.</summary>
    public decimal Price { get; }

    /// <summary>Количество единиц товара.</summary>
    public int Quantity { get; }
}
