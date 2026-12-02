using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ShopRazor.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    [BindProperty(SupportsGet = true)]
    public int Code { get; set; }

    public string Title => Code switch
    {
        403 => "Доступ запрещён",
        404 => "Страница не найдена",
        _ => "Что-то пошло не так",
    };

    public string Message => Code switch
    {
        403 => "У вас нет прав для просмотра этой страницы.",
        404 => "Возможно, страница была удалена или адрес введён с ошибкой.",
        _ => "При обработке запроса произошла ошибка. Попробуйте позже.",
    };

    private readonly ILogger<ErrorModel> _logger;

    public ErrorModel(ILogger<ErrorModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        if (Code >= 500)
        {
            _logger.LogError("Ошибка {Code}. Request ID: {RequestId}", Code, RequestId);
        }
    }
}
