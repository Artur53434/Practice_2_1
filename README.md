# Практика 2.1

Решение заданий с практики в НОРБИТ (курс MyAcademy, C#/.NET). Всё собрано под `net10.0`, в проектах включены nullable-ссылочные типы, XML-документация и `TreatWarningsAsErrors`.

## Что где лежит

- `Task01_Diamond` — ромб из X. Длина диагонали должна быть положительным нечётным числом.
- `Task02_Products` — класс `Product` с вводом с консоли и переопределённым `ToString`.
- `Task03_SmartStack` — свой стек `SmartStack<T>` на массиве: `Push`, `PushRange`, `Pop`, `Peek`, `Contains`, индексатор и обход от вершины к основанию.
- `Task04_OrderProcessing` — обработка заказов на делегатах и событиях, с подпиской/отпиской и изоляцией ошибок подписчиков.
- `Task05_StoreAnalytics` — отчёты по магазину на LINQ: каталог с фильтрами и пагинацией, категории, топ продаж, отложенное выполнение.
- `Task06_BookingSystem` — `BookingService` и тесты на MSTest с fake-объектами.
- `Task07_CrudDatabase` — CRUD для таблицы товаров через ADO.NET и EF Core, SQL Server LocalDB, строка подключения в `appsettings.json`.
- `Task08_ApiIntegration` — запрос курсов ЦБ РФ и работа с `dummy.restapiexample.com`, плюс коллекция Postman.
- `Финальное задание` — веб-приложение для учёта личных финансов (ASP.NET Core Web API, EF Core, SQLite, Vue 3). Это отдельный репозиторий, подробности в его README.

В каждой папке с заданием есть свой `README.md`.

## Запуск

Нужен .NET SDK 10 или новее. Для 7-го задания — SQL Server LocalDB, для 8-го — интернет.

```powershell
# консольные задания
dotnet run --project Task01_Diamond/DiamondApp
dotnet run --project Task02_Products/ProductsApp
dotnet run --project Task03_SmartStack/SmartStackApp
dotnet run --project Task04_OrderProcessing/OrderProcessingApp
dotnet run --project Task05_StoreAnalytics/StoreAnalytics
dotnet run --project Task07_CrudDatabase/src/CrudDatabase.Cli
dotnet run --project Task08_ApiIntegration/ApiIntegrationApp -- cbr 14.01.2025
```

Тесты шестого задания:

```powershell
dotnet test Task06_BookingSystem/BookingSystem.sln
```

Для 7-го задания можно выбрать провайдер через аргумент:

```powershell
dotnet run --project Task07_CrudDatabase/src/CrudDatabase.Cli -- --provider EntityFramework
```

По 8-му заданию команды для сотрудников:

```powershell
dotnet run --project Task08_ApiIntegration/ApiIntegrationApp -- employees demo
dotnet run --project Task08_ApiIntegration/ApiIntegrationApp -- employees list
```
