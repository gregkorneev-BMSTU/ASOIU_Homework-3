using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Controllers;

/// <summary>
/// Контроллер отчета по рейсам и авиакомпаниям.
/// </summary>
// Контроллер получает данные для отчёта через LINQ-запросы и собирает ViewModel.
// View после этого отвечает только за отображение уже подготовленных результатов.
public class ReportController : Controller
{
    /// <summary>
    /// Показывает отчет из трех разделов.
    /// </summary>
    /// <returns>Страница отчета.</returns>
    public IActionResult Index()
    {
        using var context = new AppDbContext();

        // Запрос 1 формирует полный список рейсов. Поскольку источник — DbSet<Flight>,
        // EF Core анализирует LINQ-выражения и переводит их в SQL.
        // Лямбды имеют форму функций, совместимых с делегатами Func<...>, но API
        // IQueryable получает их как деревья Expression<Func<...>>, чтобы разобрать,
        // какие столбцы, условия и агрегаты следует включить в SQL.
        var fullFlights = context.Flights
            // Include загружает связанную Airline, чтобы получить её Name через
            // навигационное свойство при построении строки отчёта.
            .Include(flight => flight.Airline)
            // OrderBy сортирует рейсы по названию по возрастанию.
            .OrderBy(flight => flight.Name)
            // Select создаёт для каждой записи объект ViewModel, содержащий только
            // столбцы, необходимые первой таблице отчёта. Это именованный
            // вспомогательный тип вместо анонимного объекта, доступный Razor View.
            .Select(flight => new FlightReportItem
            {
                Name = flight.Name,
                AirlineName = flight.Airline!.Name,
                DistanceKm = flight.DistanceKm
            })
            // ToList является точкой выполнения запроса: SQL отправляется в БД,
            // а полученные строки материализуются в List<FlightReportItem>.
            .ToList();

        // Запрос 2 вычисляет агрегат «количество рейсов по авиакомпаниям».
        var flightCounts = context.Flights
            // GroupBy объединяет рейсы с одинаковым названием авиакомпании в группы.
            // Лямбда передаётся LINQ как функция выбора ключа группировки.
            .GroupBy(flight => flight.Airline!.Name)
            .Select(group => new FlightCountReportItem
            {
                // group.Key — общее значение ключа текущей группы, здесь название
                // авиакомпании, по которому были объединены рейсы.
                AirlineName = group.Key,
                // Count() подсчитывает количество рейсов внутри текущей группы.
                Count = group.Count()
            })
            // После агрегации строки отчёта сортируются по названию авиакомпании.
            .OrderBy(item => item.AirlineName)
            // Материализация отделяет выполненный запрос от дальнейшей передачи во View.
            .ToList();

        // Запрос 3 вычисляет среднюю дальность для каждой авиакомпании.
        var averageDistances = context.Flights
            .GroupBy(flight => flight.Airline!.Name)
            .Select(group => new AverageDistanceReportItem
            {
                AirlineName = group.Key,
                // Average вычисляет среднее внутри группы. Лямбда
                // flight => flight.DistanceKm передаётся в LINQ как функция выбора
                // числового поля, значения которого нужно усреднить.
                AverageDistanceKm = group.Average(flight => flight.DistanceKm)
            })
            // OrderByDescending сортирует результаты по средней дальности по убыванию:
            // авиакомпании с наибольшим средним значением выводятся первыми.
            .OrderByDescending(item => item.AverageDistanceKm)
            // До ToList запрос остаётся описанием вычислений; здесь EF Core выполняет
            // соответствующий SQL и создаёт список объектов AverageDistanceReportItem.
            .ToList();

        // Один объект ReportViewModel объединяет результаты трёх запросов и служит
        // строго типизированным контрактом между контроллером и Razor View.
        return View(new ReportViewModel
        {
            Flights = fullFlights,
            FlightCounts = flightCounts,
            AverageDistances = averageDistances
        });
    }
}
