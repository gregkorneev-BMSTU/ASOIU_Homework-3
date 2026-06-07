namespace ASOIU_Homework_3.Models;

/// <summary>
/// Рейс: основная таблица, сторона «много».
/// </summary>
// Entity-класс основной таблицы Flights. EF Core сопоставляет свойства объекта
// Flight со столбцами одной записи о рейсе.
public class Flight
{
    /// <summary>
    /// Идентификатор рейса, первичный ключ.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор авиакомпании, внешний ключ.
    /// </summary>
    // Внешний ключ хранит Id связанной авиакомпании и соединяет таблицу Flights
    // со справочной таблицей Airlines.
    public int AirlineId { get; set; }

    /// <summary>
    /// Авиакомпания, выполняющая рейс.
    /// </summary>
    // Навигационное свойство даёт доступ от рейса к связанному объекту Airline.
    // Пара AirlineId/Airline используется EF Core при построении внешнего ключа
    // и объектной связи между таблицами.
    public Airline? Airline { get; set; }

    /// <summary>
    /// Название рейса или маршрута.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Дальность маршрута в километрах.
    /// </summary>
    // Числовое поле варианта 14. По нему выполняются проверка неотрицательности
    // и расчёт средней дальности в отчёте.
    public int DistanceKm { get; set; }
}
