using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASOIU_Homework_3.Models;

/// <summary>
/// Модель формы добавления и редактирования рейса.
/// </summary>
// Это ViewModel, а не Entity и не таблица базы данных. Она содержит ровно те данные,
// которые контроллер передаёт во View формы и получает обратно после отправки.
public class FlightFormViewModel
{
    /// <summary>
    /// Идентификатор рейса.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор выбранной авиакомпании.
    /// </summary>
    public int AirlineId { get; set; }

    /// <summary>
    /// Название рейса или маршрута.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Дальность маршрута в километрах.
    /// </summary>
    public int DistanceKm { get; set; }

    /// <summary>
    /// Список авиакомпаний для выпадающего списка.
    /// </summary>
    // List<SelectListItem> — обобщённая коллекция элементов HTML-списка select.
    // Она позволяет показать названия авиакомпаний, отправляя контроллеру их Id.
    public List<SelectListItem> Airlines { get; set; } = new();
}
