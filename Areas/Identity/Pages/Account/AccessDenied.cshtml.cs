using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ShopRazor.Areas.Identity.Pages.Account;

public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        // Отдаём именно 403, чтобы статус-код соответствовал «Доступ запрещён».
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
