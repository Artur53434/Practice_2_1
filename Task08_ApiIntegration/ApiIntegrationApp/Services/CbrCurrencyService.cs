using System.Globalization;
using System.Xml.Linq;
using ApiIntegrationApp.Models;

namespace ApiIntegrationApp.Services;

/// <summary>
/// Клиент для получения курсов валют с сайта ЦБ РФ.
/// </summary>
public sealed class CbrCurrencyService
{
    private const string BaseUrl = "https://www.cbr.ru/scripts/XML_daily.asp";

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Создаёт клиент ЦБ РФ.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент.</param>
    public CbrCurrencyService(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }

    /// <summary>
    /// Загружает курсы валют на указанную дату.
    /// </summary>
    /// <param name="date">Дата, на которую нужны курсы.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Курсы валют.</returns>
    /// <exception cref="HttpRequestException">Сервис вернул неуспешный HTTP-статус.</exception>
    /// <exception cref="InvalidOperationException">Ответ имеет неожиданный формат.</exception>
    public async Task<CbrDailyRates> GetDailyRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        string requestUrl =
            $"{BaseUrl}?date_req={date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}";

        using HttpResponseMessage response = await _httpClient.GetAsync(requestUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using Stream contentStream =
            await response.Content.ReadAsStreamAsync(cancellationToken);
        XDocument document = await XDocument.LoadAsync(contentStream, LoadOptions.None, cancellationToken);

        XElement root = document.Root
            ?? throw new InvalidOperationException("Ответ ЦБ РФ не содержит корневого элемента.");

        DateOnly responseDate = ParseDate(root.Attribute("Date")?.Value);

        List<CbrCurrency> currencies = root
            .Elements("Valute")
            .Select(ParseCurrency)
            .ToList();

        if (currencies.Count == 0)
        {
            throw new InvalidOperationException($"ЦБ РФ не вернул курсы валют на {date:dd.MM.yyyy}.");
        }

        return new CbrDailyRates(responseDate, currencies);
    }

    private static CbrCurrency ParseCurrency(XElement element)
    {
        string charCode = GetRequiredText(element, "CharCode");
        string name = GetRequiredText(element, "Name");
        int nominal = int.Parse(GetRequiredText(element, "Nominal"), CultureInfo.InvariantCulture);
        decimal value = ParseDecimal(GetRequiredText(element, "Value"));
        decimal unitRate = ParseDecimal(GetRequiredText(element, "VunitRate"));

        return new CbrCurrency(charCode, name, nominal, value, unitRate);
    }

    private static string GetRequiredText(XElement element, string localName) =>
        element.Element(localName)?.Value.Trim()
        ?? throw new InvalidOperationException($"В ответе ЦБ РФ отсутствует элемент {localName}.");

    private static decimal ParseDecimal(string value) =>
        decimal.Parse(
            value.Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture);

    private static DateOnly ParseDate(string? value)
    {
        if (DateOnly.TryParseExact(
                value,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date))
        {
            return date;
        }

        throw new InvalidOperationException($"Не удалось разобрать дату курсов ЦБ РФ: «{value}».");
    }
}
