namespace ASOIU_Homework_3.Models;

/// <summary>
/// Авиакомпания: справочная таблица, сторона «один».
/// </summary>
// Entity-класс представляет сущность предметной области, которую EF Core хранит
// в таблице Airlines. Каждый объект Airline соответствует одной строке таблицы.
public class Airline
{
    /// <summary>
    /// Идентификатор авиакомпании, первичный ключ.
    /// </summary>
    // По соглашениям EF Core свойство Id распознаётся как первичный ключ:
    // оно однозначно идентифицирует запись авиакомпании.
    public int Id { get; set; }

    /// <summary>
    /// Название авиакомпании.
    /// </summary>
    // Обычное поле Entity-модели, которое сохраняется в столбце Name таблицы Airlines.
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Рейсы, связанные с авиакомпанией.
    /// </summary>
    // ICollection<Flight> — обобщённая коллекция: параметр типа Flight гарантирует,
    // что коллекция содержит именно рейсы.
    // Flights — навигационное свойство EF Core. Оно представляет сторону «много»
    // связи one-to-many: одной авиакомпании может соответствовать много рейсов.
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
