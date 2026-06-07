using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Controllers;

/// <summary>
/// Контроллер CRUD-операций для основной таблицы рейсов.
/// </summary>
// В MVC этот контроллер связывает страницы рейсов с основной таблицей Flights
// и реализует её CRUD-операции: просмотр, добавление, изменение и удаление.
public class FlightsController : Controller
{
    /// <summary>
    /// Показывает список всех рейсов с названиями авиакомпаний.
    /// </summary>
    /// <returns>Страница списка рейсов.</returns>
    public IActionResult Index()
    {
        using var context = new AppDbContext();
        var flights = context.Flights
            // Include подгружает навигационное свойство Airline в том же запросе,
            // чтобы View могло вывести название авиакомпании для каждого рейса.
            // Лямбда flight => flight.Airline указывает, какую связь нужно загрузить.
            .Include(flight => flight.Airline)
            // OrderBy и ToList — LINQ: сначала формируется сортировка, затем запрос
            // выполняется и результат материализуется в список.
            .OrderBy(flight => flight.Name)
            .ToList();

        return View(flights);
    }

    /// <summary>
    /// Показывает форму добавления рейса.
    /// </summary>
    /// <returns>Страница добавления рейса.</returns>
    public IActionResult Create()
    {
        using var context = new AppDbContext();
        // Вспомогательный метод добавляет к ViewModel элементы выпадающего списка.
        return View(CreateFlightFormViewModel(context, new FlightFormViewModel()));
    }

    /// <summary>
    /// Добавляет рейс.
    /// </summary>
    /// <param name="model">Данные формы рейса.</param>
    /// <returns>Переход к списку или форма с ошибками.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(FlightFormViewModel model)
    {
        using var context = new AppDbContext();
        // Общая валидация вынесена в отдельный метод, чтобы правила Create и Edit
        // оставались одинаковыми и не дублировались.
        ValidateFlightForm(context, model);

        if (!ModelState.IsValid)
        {
            return View(CreateFlightFormViewModel(context, model));
        }

        context.Flights.Add(new Flight
        {
            AirlineId = model.AirlineId,
            Name = model.Name.Trim(),
            DistanceKm = model.DistanceKm
        });
        context.SaveChanges();

        TempData["SuccessMessage"] = "Рейс добавлен.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Показывает форму редактирования рейса.
    /// </summary>
    /// <param name="id">Идентификатор рейса.</param>
    /// <returns>Страница редактирования или ошибка 404.</returns>
    public IActionResult Edit(int id)
    {
        using var context = new AppDbContext();
        var flight = context.Flights.Find(id);
        if (flight is null)
        {
            return NotFound();
        }

        var model = new FlightFormViewModel
        {
            Id = flight.Id,
            AirlineId = flight.AirlineId,
            Name = flight.Name,
            DistanceKm = flight.DistanceKm
        };

        return View(CreateFlightFormViewModel(context, model));
    }

    /// <summary>
    /// Сохраняет изменения рейса.
    /// </summary>
    /// <param name="id">Идентификатор рейса.</param>
    /// <param name="model">Данные формы рейса.</param>
    /// <returns>Переход к списку или форма с ошибками.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, FlightFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        using var context = new AppDbContext();
        ValidateFlightForm(context, model);

        if (!ModelState.IsValid)
        {
            return View(CreateFlightFormViewModel(context, model));
        }

        var flight = context.Flights.Find(id);
        if (flight is null)
        {
            return NotFound();
        }

        flight.AirlineId = model.AirlineId;
        flight.Name = model.Name.Trim();
        flight.DistanceKm = model.DistanceKm;
        context.SaveChanges();

        TempData["SuccessMessage"] = "Рейс обновлен.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Показывает страницу подтверждения удаления рейса.
    /// </summary>
    /// <param name="id">Идентификатор рейса.</param>
    /// <returns>Страница подтверждения или ошибка 404.</returns>
    public IActionResult Delete(int id)
    {
        using var context = new AppDbContext();
        var flight = context.Flights
            // Связанная Airline нужна странице подтверждения для показа её названия.
            .Include(item => item.Airline)
            .FirstOrDefault(item => item.Id == id);

        if (flight is null)
        {
            return NotFound();
        }

        return View(flight);
    }

    /// <summary>
    /// Удаляет рейс.
    /// </summary>
    /// <param name="id">Идентификатор рейса.</param>
    /// <returns>Переход к списку рейсов.</returns>
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        using var context = new AppDbContext();
        var flight = context.Flights.Find(id);
        if (flight is null)
        {
            return NotFound();
        }

        context.Flights.Remove(flight);
        context.SaveChanges();

        TempData["SuccessMessage"] = "Рейс удален.";
        return RedirectToAction(nameof(Index));
    }

    private static FlightFormViewModel CreateFlightFormViewModel(AppDbContext context, FlightFormViewModel model)
    {
        model.Airlines = context.Airlines
            // Лямбды в цепочке LINQ описывают преобразования данных. Для IQueryable
            // EF Core хранит их как деревья выражений и переводит поддерживаемые части в SQL.
            .OrderBy(airline => airline.Name)
            // Select проецирует каждую Entity Airline во вспомогательный SelectListItem,
            // который MVC использует как пункт HTML-выпадающего списка.
            .Select(airline => new SelectListItem
            {
                Value = airline.Id.ToString(),
                Text = airline.Name,
                Selected = airline.Id == model.AirlineId
            })
            // ToList выполняет запрос и записывает готовые пункты в ViewModel формы.
            .ToList();

        return model;
    }

    private void ValidateFlightForm(AppDbContext context, FlightFormViewModel model)
    {
        // ValidateFlightForm отвечает за серверную проверку данных формы до записи в БД.
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            // AddModelError связывает сообщение со свойством формы, поэтому Razor
            // покажет пользователю ошибку рядом с соответствующим полем.
            ModelState.AddModelError(nameof(model.Name), "Введите название рейса.");
        }

        // Требование варианта 14: дальность маршрута не должна быть отрицательной.
        if (model.DistanceKm < 0)
        {
            ModelState.AddModelError(nameof(model.DistanceKm), "Дальность маршрута не может быть отрицательной.");
        }

        // Any — LINQ-проверка существования выбранной авиакомпании. EF Core переводит
        // лямбду airline => airline.Id == model.AirlineId в SQL-условие EXISTS.
        if (!context.Airlines.Any(airline => airline.Id == model.AirlineId))
        {
            ModelState.AddModelError(nameof(model.AirlineId), "Выберите существующую авиакомпанию.");
        }
    }
}
