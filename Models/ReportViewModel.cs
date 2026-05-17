namespace ASOIU_Homework_3.Models;

/// <summary>
/// Модель страницы отчета.
/// </summary>
public class ReportViewModel
{
    /// <summary>
    /// Полный список рейсов.
    /// </summary>
    public List<FlightReportItem> Flights { get; set; } = new();

    /// <summary>
    /// Количество рейсов по авиакомпаниям.
    /// </summary>
    public List<FlightCountReportItem> FlightCounts { get; set; } = new();

    /// <summary>
    /// Средняя дальность маршрута по авиакомпаниям.
    /// </summary>
    public List<AverageDistanceReportItem> AverageDistances { get; set; } = new();
}

/// <summary>
/// Строка отчета полного списка рейсов.
/// </summary>
public class FlightReportItem
{
    /// <summary>
    /// Название рейса или маршрута.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Название авиакомпании.
    /// </summary>
    public string AirlineName { get; set; } = string.Empty;

    /// <summary>
    /// Дальность маршрута в километрах.
    /// </summary>
    public int DistanceKm { get; set; }
}

/// <summary>
/// Строка отчета количества рейсов по авиакомпаниям.
/// </summary>
public class FlightCountReportItem
{
    /// <summary>
    /// Название авиакомпании.
    /// </summary>
    public string AirlineName { get; set; } = string.Empty;

    /// <summary>
    /// Количество рейсов.
    /// </summary>
    public int Count { get; set; }
}

/// <summary>
/// Строка отчета средней дальности маршрута по авиакомпаниям.
/// </summary>
public class AverageDistanceReportItem
{
    /// <summary>
    /// Название авиакомпании.
    /// </summary>
    public string AirlineName { get; set; } = string.Empty;

    /// <summary>
    /// Средняя дальность маршрута в километрах.
    /// </summary>
    public double AverageDistanceKm { get; set; }
}
