using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projo.Models;
using Projo.Data;

namespace Projo.Controllers
{
    public class WardsController : Controller
    {
        private readonly ProjoDbContext _context;

        public WardsController(ProjoDbContext context)
        {
            _context = context;
        }

        // ===========================
        // GET: Wards
        // ===========================
        public async Task<IActionResult> Index()
        {
            var wards = await _context.Wards
                .Include(w => w.County)
                .ToListAsync();

            return View(wards);
        }

        // ===========================
        // GET: Wards/Details/5
        // ===========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Wards
                .Include(w => w.County)
                .Include(w => w.Projects)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null) return NotFound();

            return View(ward);
        }

        // ===========================
        // GET: Wards/Create
        // ===========================
        public IActionResult Create()
        {
            LoadCountiesDropDown();
            return View();
        }

        // ===========================
        // POST: Wards/Create
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("WardName,CountyId,WardCode,Population,WardRepresentative,IsActive")]
            Ward ward)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadCountiesDropDown(ward.CountyId);
            return View(ward);
        }

        // ===========================
        // GET: Wards/Edit/5
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Wards.FindAsync(id);
            if (ward == null) return NotFound();

            LoadCountiesDropDown(ward.CountyId);
            return View(ward);
        }

        // ===========================
        // POST: Wards/Edit/5
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("WardId,WardName,CountyId,WardCode,Population,WardRepresentative,IsActive")]
            Ward ward)
        {
            if (id != ward.WardId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ward);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WardExists(ward.WardId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadCountiesDropDown(ward.CountyId);
            return View(ward);
        }

        // ===========================
        // GET: Wards/Delete/5
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Wards
                .Include(w => w.County)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null) return NotFound();

            return View(ward);
        }

        // ===========================
        // POST: Wards/Delete/5
        // ===========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ward = await _context.Wards.FindAsync(id);
            if (ward != null)
            {
                _context.Wards.Remove(ward);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ===========================
        // Helpers
        // ===========================
        private void LoadCountiesDropDown(int? selectedCounty = null)
        {
            ViewBag.CountyId = new SelectList(
                _context.Counties.Where(c => c.IsActive),
                "CountyId",
                "CountyName",
                selectedCounty
            );
        }

        private bool WardExists(int id)
        {
            return _context.Wards.Any(e => e.WardId == id);
        }
    }
}
