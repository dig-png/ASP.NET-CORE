using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShopRazor.Data;
using ShopRazor.Models;

namespace ShopRazor.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db) => _db = db;

    public IReadOnlyList<Product> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        // SQLite хранит decimal как TEXT, поэтому сортируем по дате добавления, а не по цене.
        Products = await _db.Products
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
