using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Data;

/// <summary>
/// Инициализатор базы данных и начальных записей.
/// </summary>
// Инициализатор отделяет подготовку базы и тестовых данных от контроллеров:
// приложение получает готовую БД при запуске, а MVC-слой занимается запросами.
public static class DbInitializer
{
    /// <summary>
    /// Создает базу данных при первом запуске и добавляет начальные данные, если база пуста.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public static void Initialize(AppDbContext context)
    {
        // EnsureCreated создаёт файл базы и таблицы при первом запуске.
        // Если база уже существует, повторно она не создаётся.
        context.Database.EnsureCreated();

        // Any() — LINQ-оператор проверки наличия хотя бы одной записи.
        // Проверка не даёт повторно добавлять начальные данные при следующих запусках.
        if (context.Airlines.Any() || context.Flights.Any())
        {
            return;
        }

        // List<Airline> — обобщённая коллекция, тип элементов которой известен
        // на этапе компиляции. Она временно хранит начальные Entity-объекты.
        var airlines = new List<Airline>
        {
            new() { Name = "Аэрофлот" },
            new() { Name = "S7 Airlines" },
            new() { Name = "Победа" },
            new() { Name = "Уральские авиалинии" }
        };

        context.Airlines.AddRange(airlines);
        // Первый SaveChanges записывает авиакомпании и получает созданные базой Id,
        // которые затем нужны как внешние ключи рейсов.
        context.SaveChanges();

        // AsNoTracking подходит для чтения без последующего редактирования объектов.
        // ToDictionary — LINQ-оператор материализации: он создаёт словарь
        // «название -> Id», чтобы быстро находить внешний ключ без повторных запросов.
        // Обе лямбды задают функции выбора ключа и значения словаря. Такие функции
        // передаются методу через делегаты Func<...>, не требуя отдельных методов.
        var airlineByName = context.Airlines
            .AsNoTracking()
            .ToDictionary(airline => airline.Name, airline => airline.Id);

        // List<Flight> — обобщённая коллекция начальных рейсов. Значения AirlineId
        // берутся из словаря и связывают каждый рейс с существующей авиакомпанией.
        var flights = new List<Flight>
        {
            new() { AirlineId = airlineByName["Аэрофлот"], Name = "Москва — Санкт-Петербург", DistanceKm = 635 },
            new() { AirlineId = airlineByName["Аэрофлот"], Name = "Москва — Сочи", DistanceKm = 1360 },
            new() { AirlineId = airlineByName["Аэрофлот"], Name = "Москва — Калининград", DistanceKm = 1085 },
            new() { AirlineId = airlineByName["S7 Airlines"], Name = "Новосибирск — Москва", DistanceKm = 2810 },
            new() { AirlineId = airlineByName["S7 Airlines"], Name = "Москва — Иркутск", DistanceKm = 4210 },
            new() { AirlineId = airlineByName["S7 Airlines"], Name = "Новосибирск — Владивосток", DistanceKm = 3720 },
            new() { AirlineId = airlineByName["Победа"], Name = "Москва — Казань", DistanceKm = 720 },
            new() { AirlineId = airlineByName["Победа"], Name = "Москва — Минеральные Воды", DistanceKm = 1345 },
            new() { AirlineId = airlineByName["Победа"], Name = "Санкт-Петербург — Сочи", DistanceKm = 1935 },
            new() { AirlineId = airlineByName["Уральские авиалинии"], Name = "Екатеринбург — Казань", DistanceKm = 715 },
            new() { AirlineId = airlineByName["Уральские авиалинии"], Name = "Екатеринбург — Санкт-Петербург", DistanceKm = 1785 },
            new() { AirlineId = airlineByName["Уральские авиалинии"], Name = "Екатеринбург — Симферополь", DistanceKm = 2365 }
        };

        context.Flights.AddRange(flights);
        // Второй SaveChanges фиксирует рейсы в таблице Flights одной транзакцией EF Core.
        context.SaveChanges();
    }
}
