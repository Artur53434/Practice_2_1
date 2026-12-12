namespace ApiIntegrationApp.Models;

/// <summary>
/// Курс одной валюты по данным ЦБ РФ.
/// </summary>
/// <param name="CharCode">Буквенный код валюты (например, USD).</param>
/// <param name="Name">Название валюты.</param>
/// <param name="Nominal">Количество единиц валюты, для которого указан курс.</param>
/// <param name="Value">Курс за <paramref name="Nominal"/> единиц.</param>
/// <param name="UnitRate">Курс за одну единицу валюты.</param>
public sealed record CbrCurrency(
    string CharCode,
    string Name,
    int Nominal,
    decimal Value,
    decimal UnitRate);
