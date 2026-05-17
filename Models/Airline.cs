namespace ASOIU_Homework_3.Models;

/// <summary>
/// Авиакомпания: справочная таблица, сторона «один».
/// </summary>
public class Airline
{
    /// <summary>
    /// Идентификатор авиакомпании, первичный ключ.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название авиакомпании.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Рейсы, связанные с авиакомпанией.
    /// </summary>
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
