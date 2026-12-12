using StoreAnalytics.Models;

namespace StoreAnalytics.Data;

/// <summary>
/// Набор воспроизводимых тестовых данных магазина.
/// Все даты фиксированы, чтобы результаты отчётов не зависели от текущего дня.
/// </summary>
public static class TestDataFactory
{
    /// <summary>
    /// Создаёт категории. Категория «Книги» намеренно не содержит товаров.
    /// </summary>
    /// <returns>Список категорий.</returns>
    public static IReadOnlyList<Category> CreateCategories() =>
    [
        new Category(1, "Продукты"),
        new Category(2, "Транспорт"),
        new Category(3, "Развлечения"),
        new Category(4, "Книги"),
    ];

    /// <summary>
    /// Создаёт поставщиков. У поставщика «Книжный дом» намеренно нет товаров.
    /// </summary>
    /// <returns>Список поставщиков.</returns>
    public static IReadOnlyList<Supplier> CreateSuppliers() =>
    [
        new Supplier(1, "ООО «Молочный мир»", 4.8m),
        new Supplier(2, "АО «Свежий хлеб»", 4.5m),
        new Supplier(3, "ООО «ТехноТранс»", 4.1m),
        new Supplier(4, "ИП Смирнов", 3.9m),
        new Supplier(5, "ООО «Книжный дом»", 4.7m),
    ];

    /// <summary>
    /// Создаёт товары. В наборе есть товары без поставщика, неактивные товары,
    /// товары с нулевым остатком, товары с одинаковой ценой и очень дорогой товар.
    /// </summary>
    /// <returns>Список товаров.</returns>
    public static IReadOnlyList<Product> CreateProducts() =>
    [
        new Product(1, "Молоко 3,2 %", 1, 1, 89.90m, 50, true, new DateTime(2025, 11, 1)),
        new Product(2, "Хлеб бородинский", 1, 2, 45.50m, 30, true, new DateTime(2025, 11, 2)),
        new Product(3, "Сыр гауда", 1, 1, 590.00m, 12, true, new DateTime(2025, 11, 3)),
        new Product(4, "Яблоки", 1, 4, 120.00m, 0, true, new DateTime(2025, 11, 4)),
        new Product(5, "Кофе зерновой", 1, 1, 1290.00m, 8, true, new DateTime(2025, 11, 5)),
        new Product(6, "Чай зелёный", 1, 2, 490.00m, 20, false, new DateTime(2025, 11, 6)),
        new Product(7, "Сыр российский", 1, 1, 590.00m, 7, true, new DateTime(2025, 11, 7)),
        new Product(8, "Молоко овсяное", 1, null, 149.90m, 15, true, new DateTime(2025, 11, 8)),
        new Product(9, "Бензин АИ-95", 2, 3, 62.00m, 1000, true, new DateTime(2025, 11, 9)),
        new Product(10, "Мойка автомобиля", 2, 3, 450.00m, 100, true, new DateTime(2025, 11, 10)),
        new Product(11, "Шиномонтаж", 2, 3, 2500.00m, 10, true, new DateTime(2025, 11, 11)),
        new Product(12, "Билет в кино", 3, 4, 400.00m, 200, true, new DateTime(2025, 11, 12)),
        new Product(13, "Настольная игра", 3, 4, 1990.00m, 5, true, new DateTime(2025, 11, 13)),
        new Product(14, "Подписка на музыку", 3, 4, 299.00m, 999, true, new DateTime(2025, 11, 14)),
        new Product(15, "Попкорн", 3, 2, 250.00m, 0, false, new DateTime(2025, 11, 15)),
        new Product(16, "Сок апельсиновый", 1, 2, 130.00m, 25, true, new DateTime(2025, 11, 16)),
        new Product(17, "Печенье овсяное", 1, 2, 95.00m, 40, true, new DateTime(2025, 11, 17)),
        new Product(18, "Кола", 3, 2, 110.00m, 60, true, new DateTime(2025, 11, 18)),
        new Product(19, "Аренда велосипеда", 2, null, 300.00m, 30, true, new DateTime(2025, 11, 19)),
        new Product(20, "Экскурсия", 3, 4, 1500.00m, 3, true, new DateTime(2025, 11, 20)),
        new Product(21, "Салфетки", 1, 1, 75.50m, 0, true, new DateTime(2025, 11, 21)),
        new Product(22, "Плед", 3, 4, 2500.00m, 12, true, new DateTime(2025, 11, 22)),
        new Product(23, "Проектор", 3, 4, 120_000.00m, 2, true, new DateTime(2025, 11, 23)),
        new Product(24, "Подарочный набор", 3, 4, 1200.00m, 4, true, new DateTime(2025, 11, 24)),
        new Product(25, "Подарочный набор", 3, 4, 1200.00m, 6, true, new DateTime(2025, 11, 25)),
    ];

    /// <summary>
    /// Создаёт заказы с фиксированными датами.
    /// Товар «Молоко 3,2 %» встречается в нескольких заказах,
    /// «Салфетки» и «Проектор» не покупались ни разу.
    /// </summary>
    /// <returns>Список заказов.</returns>
    public static IReadOnlyList<Order> CreateOrders() =>
    [
        new Order(1, 101, new DateTime(2026, 1, 5),
        [
            new OrderItem(1, 2, 89.90m),
            new OrderItem(2, 1, 45.50m),
            new OrderItem(3, 1, 590.00m),
        ]),
        new Order(2, 102, new DateTime(2026, 1, 10),
        [
            new OrderItem(1, 1, 89.90m),
            new OrderItem(9, 40, 62.00m),
            new OrderItem(12, 2, 400.00m),
        ]),
        new Order(3, 103, new DateTime(2026, 1, 15),
        [
            new OrderItem(5, 1, 1290.00m),
            new OrderItem(13, 1, 1990.00m),
            new OrderItem(14, 1, 299.00m),
        ]),
        new Order(4, 101, new DateTime(2026, 1, 20),
        [
            new OrderItem(4, 3, 120.00m),
            new OrderItem(7, 1, 590.00m),
            new OrderItem(16, 2, 130.00m),
        ]),
        new Order(5, 104, new DateTime(2026, 1, 25),
        [
            new OrderItem(1, 3, 89.90m),
            new OrderItem(11, 1, 2500.00m),
            new OrderItem(17, 2, 95.00m),
        ]),
        new Order(6, 102, new DateTime(2026, 2, 2),
        [
            new OrderItem(3, 2, 590.00m),
            new OrderItem(18, 3, 110.00m),
            new OrderItem(20, 1, 1500.00m),
        ]),
        new Order(7, 105, new DateTime(2026, 2, 8),
        [
            new OrderItem(9, 30, 62.00m),
            new OrderItem(10, 1, 450.00m),
            new OrderItem(12, 1, 400.00m),
            new OrderItem(14, 2, 299.00m),
            new OrderItem(15, 2, 250.00m),
        ]),
        new Order(8, 103, new DateTime(2026, 2, 14),
        [
            new OrderItem(2, 2, 45.50m),
            new OrderItem(5, 1, 1290.00m),
            new OrderItem(7, 2, 590.00m),
            new OrderItem(16, 1, 130.00m),
            new OrderItem(24, 1, 1200.00m),
        ]),
        new Order(9, 104, new DateTime(2026, 2, 20),
        [
            new OrderItem(1, 1, 89.90m),
            new OrderItem(13, 1, 1990.00m),
            new OrderItem(18, 2, 110.00m),
            new OrderItem(22, 1, 2500.00m),
        ]),
        new Order(10, 105, new DateTime(2026, 3, 1),
        [
            new OrderItem(3, 1, 590.00m),
            new OrderItem(7, 1, 590.00m),
            new OrderItem(17, 1, 95.00m),
            new OrderItem(25, 1, 1200.00m),
        ]),
    ];
}
