namespace ASOIU_Homework_3.Models;

/// <summary>
/// Модель формы добавления и редактирования авиакомпании.
/// </summary>
public class AirlineFormViewModel
{
    /// <summary>
    /// Идентификатор авиакомпании.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название авиакомпании.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
