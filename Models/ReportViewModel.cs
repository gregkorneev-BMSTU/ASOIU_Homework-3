namespace ASOIU_Homework_3.Models;

// ReportViewModel описывает данные всей страницы отчёта и не отображается
// на таблицу БД. Контроллер заполняет её результатами нескольких LINQ-запросов.
public class ReportViewModel
{
    public List<FlightReportItem> Flights { get; set; } = new();

    public List<FlightCountReportItem> FlightCounts { get; set; } = new();

    public List<AverageDistanceReportItem> AverageDistances { get; set; } = new();
}

// Отчётные строки вынесены в отдельные вспомогательные типы, потому что каждый
// раздел таблицы имеет свой набор столбцов. В отличие от Entity-моделей, эти классы
// предназначены только для отображения вычисленных и объединённых данных.
public class FlightReportItem
{
    public string Name { get; set; } = string.Empty;

    public string AirlineName { get; set; } = string.Empty;

    public int DistanceKm { get; set; }
}

// Этот именованный вспомогательный тип выполняет роль проекции результата LINQ.
// Именованный класс удобнее анонимного типа, потому что его можно передать во View.
public class FlightCountReportItem
{
    public string AirlineName { get; set; } = string.Empty;

    public int Count { get; set; }
}

// ViewModel отличается от Entity тем, что AverageDistanceKm не хранится в таблице:
// значение вычисляется запросом Average и существует только для отчёта.
public class AverageDistanceReportItem
{
    public string AirlineName { get; set; } = string.Empty;

    public double AverageDistanceKm { get; set; }
}
