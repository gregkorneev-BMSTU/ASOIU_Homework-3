namespace ASOIU_Homework_3.Models;

// Entity-класс основной таблицы Flights. EF Core сопоставляет свойства объекта
// Flight со столбцами одной записи о рейсе.
public class Flight
{
    public int Id { get; set; }

    // Внешний ключ хранит Id связанной авиакомпании и соединяет таблицу Flights
    // со справочной таблицей Airlines.
    public int AirlineId { get; set; }

    // Навигационное свойство даёт доступ от рейса к связанному объекту Airline.
    // Пара AirlineId/Airline используется EF Core при построении внешнего ключа
    // и объектной связи между таблицами.
    public Airline? Airline { get; set; }

    public string Name { get; set; } = string.Empty;

    // Числовое поле варианта 14. По нему выполняются проверка неотрицательности
    // и расчёт средней дальности в отчёте.
    public int DistanceKm { get; set; }
}
