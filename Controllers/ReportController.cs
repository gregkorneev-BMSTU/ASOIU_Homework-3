using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Controllers;

/// <summary>
/// Контроллер отчета по рейсам и авиакомпаниям.
/// </summary>
public class ReportController : Controller
{
    /// <summary>
    /// Показывает отчет из трех разделов.
    /// </summary>
    /// <returns>Страница отчета.</returns>
    public IActionResult Index()
    {
        using var context = new AppDbContext();

        var fullFlights = context.Flights
            .Include(flight => flight.Airline)
            .OrderBy(flight => flight.Name)
            .Select(flight => new FlightReportItem
            {
                Name = flight.Name,
                AirlineName = flight.Airline!.Name,
                DistanceKm = flight.DistanceKm
            })
            .ToList();

        var flightCounts = context.Flights
            .GroupBy(flight => flight.Airline!.Name)
            .Select(group => new FlightCountReportItem
            {
                AirlineName = group.Key,
                Count = group.Count()
            })
            .OrderBy(item => item.AirlineName)
            .ToList();

        var averageDistances = context.Flights
            .GroupBy(flight => flight.Airline!.Name)
            .Select(group => new AverageDistanceReportItem
            {
                AirlineName = group.Key,
                AverageDistanceKm = group.Average(flight => flight.DistanceKm)
            })
            .OrderByDescending(item => item.AverageDistanceKm)
            .ToList();

        return View(new ReportViewModel
        {
            Flights = fullFlights,
            FlightCounts = flightCounts,
            AverageDistances = averageDistances
        });
    }
}
