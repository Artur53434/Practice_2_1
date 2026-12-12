using OrderProcessingApp.Models;

namespace OrderProcessingApp.Delegates;

/// <summary>
/// Вычисляет стоимость одной позиции заказа с учётом преобразованной цены.
/// </summary>
/// <param name="item">Исходная позиция заказа.</param>
/// <param name="transformedUnitPrice">Цена единицы после преобразования.</param>
/// <returns>Стоимость позиции.</returns>
public delegate decimal ItemTotalCalculator(OrderItem item, decimal transformedUnitPrice);
