using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShopRazor.Data;
using ShopRazor.Models;

namespace ShopRazor.Pages;

public class ProductModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public ProductModel(ApplicationDbContext db) => _db = db;

    public Product Product { get; private set; } = null!;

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
}
