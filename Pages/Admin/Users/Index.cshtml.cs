using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShopRazor.Data;

namespace ShopRazor.Pages.Admin.Users;

public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public record UserRow(string Id, string? Email, string? FullName, bool IsAdmin, bool IsCurrentUser);

    public IReadOnlyList<UserRow> Users { get; private set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        var adminIds = (await _userManager.GetUsersInRoleAsync("Admin")).Select(u => u.Id).ToHashSet();
        var currentUserId = _userManager.GetUserId(User);

        Users = (await _userManager.Users.OrderBy(u => u.Email).ToListAsync())
            .Select(u => new UserRow(u.Id, u.Email, u.FullName, adminIds.Contains(u.Id), u.Id == currentUserId))
            .ToList();
    }

    public async Task<IActionResult> OnPostChangeRoleAsync(string id, string role)
    {
        if (role is not ("Admin" or "User"))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (user.Id == _userManager.GetUserId(User) && role == "User")
        {
            StatusMessage = "Нельзя снять права администратора с самого себя.";
            return RedirectToPage();
        }

        if (role == "Admin")
        {
            await EnsureRoleAsync(user, "Admin", add: true);
            await EnsureRoleAsync(user, "User", add: true);
        }
        else
        {
            await EnsureRoleAsync(user, "Admin", add: false);
            await EnsureRoleAsync(user, "User", add: true);
        }

        StatusMessage = role == "Admin"
            ? $"Пользователь {user.Email} назначен администратором."
            : $"Пользователь {user.Email} переведён в обычные пользователи.";

        return RedirectToPage();
    }

    private async Task EnsureRoleAsync(ApplicationUser user, string role, bool add)
    {
        var inRole = await _userManager.IsInRoleAsync(user, role);
        if (add && !inRole)
        {
            await _userManager.AddToRoleAsync(user, role);
        }
        else if (!add && inRole)
        {
            await _userManager.RemoveFromRoleAsync(user, role);
        }
    }
}
