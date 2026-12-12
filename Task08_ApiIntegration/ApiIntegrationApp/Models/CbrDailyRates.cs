namespace ApiIntegrationApp.Models;

/// <summary>
/// Набор курсов ЦБ РФ на конкретную дату.
/// </summary>
/// <param name="Date">Дата, на которую опубликованы курсы.</param>
/// <param name="Currencies">Курсы валют.</param>
public sealed record CbrDailyRates(
    DateOnly Date,
    IReadOnlyList<CbrCurrency> Currencies);
