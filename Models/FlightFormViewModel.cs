using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASOIU_Homework_3.Models;

// Это ViewModel, а не Entity и не таблица базы данных. Она содержит ровно те данные,
// которые контроллер передаёт во View формы и получает обратно после отправки.
public class FlightFormViewModel
{
    public int Id { get; set; }

    public int AirlineId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DistanceKm { get; set; }

    // List<SelectListItem> — обобщённая коллекция элементов HTML-списка select.
    // Она позволяет показать названия авиакомпаний, отправляя контроллеру их Id.
    public List<SelectListItem> Airlines { get; set; } = new();
}
