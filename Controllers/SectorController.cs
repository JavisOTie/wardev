using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projo.Data;
using Projo.Models;

namespace Projo.Controllers
{
    public class SectorController : Controller
    {
        private readonly ProjoDbContext _context;

        public SectorController(ProjoDbContext context)
        {
            _context = context;
        }

        // =============================
        // INDEX (LIST)
        // =============================
        public async Task<IActionResult> Index()
        {
            var sectors = await _context.Sectors
                .OrderBy(s => s.SectorName)
                .ToListAsync();

            return View(sectors);
        }

        // =============================
        // DETAILS
        // =============================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sector = await _context.Sectors
                .Include(s => s.Projects)
                .FirstOrDefaultAsync(s => s.SectorId == id);

            if (sector == null) return NotFound();

            return View(sector);
        }

        // =============================
        // CREATE (GET)
        // =============================
        public IActionResult Create()
        {
            return View();
        }

        // =============================
        // CREATE (POST)
        // =============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sector sector)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sector);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(sector);
        }

        // =============================
        // EDIT (GET)
        // =============================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sector = await _context.Sectors.FindAsync(id);
            if (sector == null) return NotFound();

            return View(sector);
        }

        // =============================
        // EDIT (POST)
        // =============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sector sector)
        {
            if (id != sector.SectorId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sector);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Sectors.Any(e => e.SectorId == sector.SectorId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(sector);
        }

        // =============================
        // DELETE (GET)
        // =============================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sector = await _context.Sectors
                .FirstOrDefaultAsync(s => s.SectorId == id);

            if (sector == null) return NotFound();

            return View(sector);
        }

        // =============================
        // DELETE (POST)
        // =============================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sector = await _context.Sectors.FindAsync(id);

            if (sector != null)
            {
                _context.Sectors.Remove(sector);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =============================
        // OPTIONAL: SOFT DELETE / TOGGLE ACTIVE
        // =============================
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var sector = await _context.Sectors.FindAsync(id);
            if (sector == null) return NotFound();

            sector.IsActive = !sector.IsActive;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
