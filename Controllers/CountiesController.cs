using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projo.Models;
using Projo.Data;

namespace Projo.Controllers
{
    public class CountiesController : Controller
    {
        private readonly ProjoDbContext _context;

        public CountiesController(ProjoDbContext context)
        {
            _context = context;
        }

        // ===========================
        // GET: Counties
        // ===========================
        public async Task<IActionResult> Index()
        {
            var counties = await _context.Counties.ToListAsync();
            return View(counties);
        }

        // ===========================
        // GET: Counties/Details/5
        // ===========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var county = await _context.Counties
                .Include(c => c.Wards)
                .Include(c => c.Projects)
                .FirstOrDefaultAsync(c => c.CountyId == id);

            if (county == null) return NotFound();

            return View(county);
        }

        // ===========================
        // GET: Counties/Create
        // ===========================
        public IActionResult Create()
        {
            return View();
        }

        // ===========================
        // POST: Counties/Create
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CountyName,CountyCode,Region,Population,IsActive")] County county)
        {
            if (ModelState.IsValid)
            {
                _context.Add(county);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(county);
        }

        // ===========================
        // GET: Counties/Edit/5
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var county = await _context.Counties.FindAsync(id);
            if (county == null) return NotFound();

            return View(county);
        }

        // ===========================
        // POST: Counties/Edit/5
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CountyId,CountyName,CountyCode,Region,Population,IsActive")] County county)
        {
            if (id != county.CountyId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(county);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CountyExists(county.CountyId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(county);
        }

        // ===========================
        // GET: Counties/Delete/5
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var county = await _context.Counties
                .FirstOrDefaultAsync(c => c.CountyId == id);

            if (county == null) return NotFound();

            return View(county);
        }

        // ===========================
        // POST: Counties/Delete/5
        // ===========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var county = await _context.Counties.FindAsync(id);
            if (county != null)
            {
                _context.Counties.Remove(county);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ===========================
        // Helper method
        // ===========================
        private bool CountyExists(int id)
        {
            return _context.Counties.Any(e => e.CountyId == id);
        }
    }
}
