using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ASOIU_Homework_3.Models;

namespace ASOIU_Homework_3.Controllers;

/// <summary>
/// Контроллер главной страницы приложения.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Показывает главное меню приложения.
    /// </summary>
    /// <returns>Главная страница.</returns>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Показывает страницу ошибки.
    /// </summary>
    /// <returns>Страница с данными ошибки.</returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
