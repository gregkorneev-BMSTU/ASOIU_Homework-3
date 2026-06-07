namespace ASOIU_Homework_3.Models;

/// <summary>
/// Модель страницы отчета.
/// </summary>
// ReportViewModel описывает данные всей страницы отчёта и не отображается
// на таблицу БД. Контроллер заполняет её результатами нескольких LINQ-запросов.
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

// Отчётные строки вынесены в отдельные вспомогательные типы, потому что каждый
// раздел таблицы имеет свой набор столбцов. В отличие от Entity-моделей, эти классы
// предназначены только для отображения вычисленных и объединённых данных.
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
// Этот именованный вспомогательный тип выполняет роль проекции результата LINQ.
// Именованный класс удобнее анонимного типа, потому что его можно передать во View.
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
// ViewModel отличается от Entity тем, что AverageDistanceKm не хранится в таблице:
// значение вычисляется запросом Average и существует только для отчёта.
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
