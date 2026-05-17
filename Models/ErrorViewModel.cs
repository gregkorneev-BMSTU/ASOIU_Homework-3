namespace ASOIU_Homework_3.Models;

/// <summary>
/// Модель страницы ошибки.
/// </summary>
public class ErrorViewModel
{
    /// <summary>
    /// Идентификатор запроса, при котором произошла ошибка.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Признак необходимости показывать идентификатор запроса.
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
