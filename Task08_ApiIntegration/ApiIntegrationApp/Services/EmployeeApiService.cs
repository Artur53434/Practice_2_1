using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ApiIntegrationApp.Models;

namespace ApiIntegrationApp.Services;

/// <summary>
/// Клиент публичного API dummy.restapiexample.com.
/// </summary>
public sealed class EmployeeApiService
{
    private const string BaseUrl = "https://dummy.restapiexample.com/";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Создаёт клиент API сотрудников.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент.</param>
    public EmployeeApiService(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        _httpClient = httpClient;
        _httpClient.BaseAddress ??= new Uri(BaseUrl);
        _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");
    }

    /// <summary>
    /// Получает список сотрудников.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список сотрудников.</returns>
    /// <exception cref="HttpRequestException">API вернул неуспешный статус.</exception>
    /// <exception cref="InvalidOperationException">API вернул неожиданный ответ.</exception>
    public async Task<IReadOnlyList<Employee>> GetEmployeesAsync(
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync("api/v1/employees", cancellationToken);
        string json = await ReadSuccessContentAsync(response, cancellationToken);

        EmployeeListResponse payload = JsonSerializer.Deserialize<EmployeeListResponse>(json, JsonOptions)
            ?? throw new InvalidOperationException("API вернул пустой ответ со списком сотрудников.");

        if (!string.Equals(payload.Status, "success", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"API вернул ошибку: {payload.Message ?? "без описания"}.");
        }

        return payload.Data ?? [];
    }

    /// <summary>
    /// Создаёт сотрудника.
    /// </summary>
    /// <param name="name">Имя сотрудника.</param>
    /// <param name="salary">Зарплата.</param>
    /// <param name="age">Возраст.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Созданный сотрудник.</returns>
    /// <exception cref="HttpRequestException">API вернул неуспешный статус.</exception>
    /// <exception cref="InvalidOperationException">API вернул неожиданный ответ.</exception>
    public async Task<Employee> CreateEmployeeAsync(
        string name,
        decimal salary,
        int age,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        // API ожидает строковые значения salary и age.
        var requestBody = new
        {
            name,
            salary = salary.ToString(CultureInfo.InvariantCulture),
            age = age.ToString(CultureInfo.InvariantCulture),
        };

        using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
            "api/v1/create",
            requestBody,
            JsonOptions,
            cancellationToken);
        string json = await ReadSuccessContentAsync(response, cancellationToken);

        CreateEmployeeResponse payload = JsonSerializer.Deserialize<CreateEmployeeResponse>(json, JsonOptions)
            ?? throw new InvalidOperationException("API вернул пустой ответ при создании сотрудника.");

        if (!string.Equals(payload.Status, "success", StringComparison.OrdinalIgnoreCase)
            || payload.Data is null)
        {
            throw new InvalidOperationException($"API не создал сотрудника: {payload.Message ?? "без описания"}.");
        }

        return new Employee(
            payload.Data.Id,
            payload.Data.Name,
            payload.Data.Salary,
            payload.Data.Age,
            ProfileImage: null);
    }

    private static async Task<string> ReadSuccessContentAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        string content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string preview = content.Length <= 300 ? content : content[..300];
            throw new HttpRequestException(
                $"API вернул {(int)response.StatusCode} {response.ReasonPhrase}. Ответ: {preview}",
                inner: null,
                response.StatusCode);
        }

        string? mediaType = response.Content.Headers.ContentType?.MediaType;
        if (mediaType is null || !mediaType.Contains("json", StringComparison.OrdinalIgnoreCase))
        {
            string preview = content.Length <= 300 ? content : content[..300];
            throw new InvalidOperationException(
                $"API вернул «{mediaType ?? "неизвестный тип"}» вместо JSON. " +
                $"Возможно, публичный сервис временно недоступен. Ответ: {preview}");
        }

        return content;
    }

    private sealed record EmployeeListResponse(
        [property: JsonPropertyName("status")] string? Status,
        [property: JsonPropertyName("data")] IReadOnlyList<Employee>? Data,
        [property: JsonPropertyName("message")] string? Message);

    private sealed record CreateEmployeeResponse(
        [property: JsonPropertyName("status")] string? Status,
        [property: JsonPropertyName("data")] CreatedEmployee? Data,
        [property: JsonPropertyName("message")] string? Message);

    private sealed record CreatedEmployee(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("salary")] decimal Salary,
        [property: JsonPropertyName("age")] int Age);
}
