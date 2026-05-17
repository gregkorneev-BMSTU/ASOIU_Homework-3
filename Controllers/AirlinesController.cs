using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Controllers;

/// <summary>
/// Контроллер CRUD-операций для справочника авиакомпаний.
/// </summary>
public class AirlinesController : Controller
{
    /// <summary>
    /// Показывает список всех авиакомпаний.
    /// </summary>
    /// <returns>Страница списка авиакомпаний.</returns>
    public IActionResult Index()
    {
        using var context = new AppDbContext();
        var airlines = context.Airlines
            .OrderBy(airline => airline.Name)
            .ToList();

        return View(airlines);
    }

    /// <summary>
    /// Показывает форму добавления авиакомпании.
    /// </summary>
    /// <returns>Страница добавления авиакомпании.</returns>
    public IActionResult Create()
    {
        return View(new AirlineFormViewModel());
    }

    /// <summary>
    /// Добавляет авиакомпанию.
    /// </summary>
    /// <param name="model">Данные формы авиакомпании.</param>
    /// <returns>Переход к списку или форма с ошибками.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AirlineFormViewModel model)
    {
        var name = model.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(nameof(model.Name), "Введите название авиакомпании.");
            return View(model);
        }

        using var context = new AppDbContext();
        context.Airlines.Add(new Airline { Name = name });
        context.SaveChanges();

        TempData["SuccessMessage"] = "Авиакомпания добавлена.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Показывает форму редактирования авиакомпании.
    /// </summary>
    /// <param name="id">Идентификатор авиакомпании.</param>
    /// <returns>Страница редактирования или ошибка 404.</returns>
    public IActionResult Edit(int id)
    {
        using var context = new AppDbContext();
        var airline = context.Airlines.Find(id);
        if (airline is null)
        {
            return NotFound();
        }

        return View(new AirlineFormViewModel
        {
            Id = airline.Id,
            Name = airline.Name
        });
    }

    /// <summary>
    /// Сохраняет измененное название авиакомпании.
    /// </summary>
    /// <param name="id">Идентификатор авиакомпании.</param>
    /// <param name="model">Данные формы авиакомпании.</param>
    /// <returns>Переход к списку или форма с ошибками.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, AirlineFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var name = model.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(nameof(model.Name), "Введите название авиакомпании.");
            return View(model);
        }

        using var context = new AppDbContext();
        var airline = context.Airlines.Find(id);
        if (airline is null)
        {
            return NotFound();
        }

        airline.Name = name;
        context.SaveChanges();

        TempData["SuccessMessage"] = "Название авиакомпании обновлено.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Показывает страницу подтверждения удаления авиакомпании.
    /// </summary>
    /// <param name="id">Идентификатор авиакомпании.</param>
    /// <returns>Страница подтверждения или ошибка 404.</returns>
    public IActionResult Delete(int id)
    {
        using var context = new AppDbContext();
        var airline = context.Airlines
            .Include(item => item.Flights)
            .FirstOrDefault(item => item.Id == id);

        if (airline is null)
        {
            return NotFound();
        }

        ViewBag.HasFlights = airline.Flights.Any();
        return View(airline);
    }

    /// <summary>
    /// Удаляет авиакомпанию, если у нее нет связанных рейсов.
    /// </summary>
    /// <param name="id">Идентификатор авиакомпании.</param>
    /// <returns>Переход к списку авиакомпаний.</returns>
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        using var context = new AppDbContext();
        var airline = context.Airlines.Find(id);
        if (airline is null)
        {
            return NotFound();
        }

        var hasFlights = context.Flights.Any(flight => flight.AirlineId == id);
        if (hasFlights)
        {
            TempData["ErrorMessage"] = "Удаление запрещено: у авиакомпании есть связанные рейсы.";
            return RedirectToAction(nameof(Index));
        }

        context.Airlines.Remove(airline);
        context.SaveChanges();

        TempData["SuccessMessage"] = "Авиакомпания удалена.";
        return RedirectToAction(nameof(Index));
    }
}
