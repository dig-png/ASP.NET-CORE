#nullable disable
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopRazor.Data;

namespace ShopRazor.Areas.Identity.Pages.Account.Manage;

public class EmailModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public EmailModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public string Email { get; set; }

    [TempData]
    public string StatusMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Введите email.")]
        [EmailAddress(ErrorMessage = "Введите корректный email.")]
        [Display(Name = "Новый email")]
        public string NewEmail { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        Email = user.Email;
        Input = new InputModel { NewEmail = user.Email };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            Email = user.Email;
            return Page();
        }

        if (Input.NewEmail == user.Email)
        {
            StatusMessage = "Email не изменён.";
            return RedirectToPage();
        }

        // Прототип без почтового шлюза: email меняется сразу, без письма-подтверждения.
        var setEmail = await _userManager.SetEmailAsync(user, Input.NewEmail);
        // Логин совпадает с email, поэтому обновляем и UserName.
        var setUserName = setEmail.Succeeded
            ? await _userManager.SetUserNameAsync(user, Input.NewEmail)
            : null;

        var errors = (setEmail.Errors ?? Enumerable.Empty<IdentityError>())
            .Concat(setUserName?.Errors ?? Enumerable.Empty<IdentityError>())
            .ToList();

        if (errors.Count > 0)
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            Email = user.Email;
            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Email изменён.";
        return RedirectToPage();
    }
}
