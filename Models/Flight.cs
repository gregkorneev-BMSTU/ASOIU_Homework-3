namespace ASOIU_Homework_3.Models;

/// <summary>
/// Рейс: основная таблица, сторона «много».
/// </summary>
public class Flight
{
    /// <summary>
    /// Идентификатор рейса, первичный ключ.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор авиакомпании, внешний ключ.
    /// </summary>
    public int AirlineId { get; set; }

    /// <summary>
    /// Авиакомпания, выполняющая рейс.
    /// </summary>
    public Airline? Airline { get; set; }

    /// <summary>
    /// Название рейса или маршрута.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Дальность маршрута в километрах.
    /// </summary>
    public int DistanceKm { get; set; }
}
