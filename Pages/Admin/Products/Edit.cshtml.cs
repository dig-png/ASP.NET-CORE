using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShopRazor.Data;
using ShopRazor.Models;

namespace ShopRazor.Pages.Admin.Products;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        Product = product;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        product.Name = Product.Name;
        product.Description = Product.Description;
        product.Price = Product.Price;
        product.ImageUrl = Product.ImageUrl;
        product.StockQuantity = Product.StockQuantity;
        product.Category = Product.Category;

        await _db.SaveChangesAsync();
        TempData["StatusMessage"] = $"Товар «{product.Name}» сохранён.";
        return RedirectToPage("./Index");
    }
}
