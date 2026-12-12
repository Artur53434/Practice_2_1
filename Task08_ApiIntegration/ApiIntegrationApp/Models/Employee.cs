using System.Text.Json.Serialization;

namespace ApiIntegrationApp.Models;

/// <summary>
/// Сотрудник из публичного API dummy.restapiexample.com.
/// </summary>
/// <param name="Id">Идентификатор сотрудника.</param>
/// <param name="Name">Имя сотрудника.</param>
/// <param name="Salary">Зарплата.</param>
/// <param name="Age">Возраст.</param>
/// <param name="ProfileImage">Ссылка на изображение профиля.</param>
public sealed record Employee(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("employee_name")] string Name,
    [property: JsonPropertyName("employee_salary")] decimal Salary,
    [property: JsonPropertyName("employee_age")] int Age,
    [property: JsonPropertyName("profile_image")] string? ProfileImage);
