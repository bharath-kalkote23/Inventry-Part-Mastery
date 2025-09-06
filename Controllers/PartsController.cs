
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryPartMastery.Data;
using InventoryPartMastery.Models;

namespace InventoryPartMastery.Controllers;

public class PartsController : Controller
{
    private readonly AppDbContext _context;
    public PartsController(AppDbContext context) => _context = context;

    // GET: Parts
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Parts.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(p => p.PartNo.Contains(s) || p.PartName.Contains(s));
        }
        var list = await query.OrderBy(p => p.PartNo).ToListAsync();
        ViewBag.Search = search;
        return View(list);
    }

    // GET: Parts/Details/5
    public async Task<IActionResult> Details(string id)
    {
        if (id == null) return NotFound();
        var part = await _context.Parts.FirstOrDefaultAsync(m => m.PartNo == id);
        if (part == null) return NotFound();
        return View(part);
    }

    // GET: Parts/Create
    public IActionResult Create() => View();

    // POST: Parts/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PartNo,PartName,PartLocation,PartBin,Quantity")] Part part)
    {
        if (ModelState.IsValid)
        {
            _context.Add(part);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(part);
    }

    // GET: Parts/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        if (id == null) return NotFound();
        var part = await _context.Parts.FindAsync(id);
        if (part == null) return NotFound();
        return View(part);
    }

    // POST: Parts/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("PartNo,PartName,PartLocation,PartBin,Quantity")] Part part)
    {
        if (id != part.PartNo) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(part);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Parts.Any(e => e.PartNo == part.PartNo)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(part);
    }

    // GET: Parts/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
        if (id == null) return NotFound();
        var part = await _context.Parts.FirstOrDefaultAsync(m => m.PartNo == id);
        if (part == null) return NotFound();
        return View(part);
    }

    // POST: Parts/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part != null)
        {
            _context.Parts.Remove(part);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
