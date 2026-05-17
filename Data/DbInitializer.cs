using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Data;

/// <summary>
/// Инициализатор базы данных и начальных записей.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Создает базу данных при первом запуске и добавляет начальные данные, если база пуста.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Airlines.Any() || context.Flights.Any())
        {
            return;
        }

        var airlines = new List<Airline>
        {
            new() { Name = "Аэрофлот" },
            new() { Name = "S7 Airlines" },
            new() { Name = "Победа" },
            new() { Name = "Уральские авиалинии" }
        };

        context.Airlines.AddRange(airlines);
        context.SaveChanges();

        var airlineByName = context.Airlines
            .AsNoTracking()
            .ToDictionary(airline => airline.Name, airline => airline.Id);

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
        context.SaveChanges();
    }
}
