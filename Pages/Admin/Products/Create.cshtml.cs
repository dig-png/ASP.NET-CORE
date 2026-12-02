using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopRazor.Data;
using ShopRazor.Models;

namespace ShopRazor.Pages.Admin.Products;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Product Product { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Product.CreatedAt = DateTime.UtcNow;
        _db.Products.Add(Product);
        await _db.SaveChangesAsync();

        TempData["StatusMessage"] = $"Товар «{Product.Name}» добавлен.";
        return RedirectToPage("./Index");
    }
}
