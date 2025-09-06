
using InventoryPartMastery.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryPartMastery.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var totalParts = await _db.Parts.CountAsync();
        var totalQty = await _db.Parts.SumAsync(p => (int?)p.Quantity) ?? 0;
        var lowStock = await _db.Parts.Where(p => p.Quantity <= 5).OrderBy(p => p.Quantity).ToListAsync();

        ViewBag.TotalParts = totalParts;
        ViewBag.TotalQty = totalQty;
        ViewBag.LowStock = lowStock;
        return View();
    }
}
