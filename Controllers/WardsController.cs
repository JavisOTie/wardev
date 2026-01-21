using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using wards.Models;

namespace wards.Controllers
{
    public class WardsController : Controller
    {
        private readonly DevelopmentManagementSystemContext _context;

        public WardsController(DevelopmentManagementSystemContext context)
        {
            _context = context;
        }

        // ===========================
        // INDEX
        // ===========================
        public async Task<IActionResult> Index()
        {
            var wards = _context.Wards.Include(w => w.County);
            return View(await wards.ToListAsync());
        }

        // ===========================
        // DETAILS
        // ===========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var ward = await _context.Wards
                .Include(w => w.County)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null)
                return NotFound();

            return View(ward);
        }

        // ===========================
        // CREATE (GET)
        // ===========================
        public IActionResult Create()
        {
            LoadCounties();
            return View();
        }

        // ===========================
        // CREATE (POST)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("WardId,WardName,CountyId,WardCode,Population,WardRepresentative,IsActive")] Ward ward)
        {
            if (!ModelState.IsValid)
            {
                LoadCounties(ward.CountyId);
                return View(ward);
            }

            try
            {
                _context.Wards.Add(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
                ModelState.AddModelError("", "An unexpected error occurred while saving the ward.");
                LoadCounties(ward.CountyId);
                return View(ward);
            }
        }

        // ===========================
        // EDIT (GET)
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var ward = await _context.Wards.FindAsync(id);
            if (ward == null)
                return NotFound();

            LoadCounties(ward.CountyId);
            return View(ward);
        }

        // ===========================
        // EDIT (POST)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("WardId,WardName,CountyId,WardCode,Population,WardRepresentative,IsActive")] Ward ward)
        {
            if (id != ward.WardId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                LoadCounties(ward.CountyId);
                return View(ward);
            }

            try
            {
                _context.Update(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WardExists(ward.WardId))
                    return NotFound();
                else
                    throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
                ModelState.AddModelError("", "Failed to update ward.");
                LoadCounties(ward.CountyId);
                return View(ward);
            }
        }

        // ===========================
        // DELETE (GET)
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var ward = await _context.Wards
                .Include(w => w.County)
                .FirstOrDefaultAsync(w => w.WardId == id);

            if (ward == null)
                return NotFound();

            return View(ward);
        }

        // ===========================
        // DELETE (POST)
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
        // HELPER METHODS
        // ===========================
        private void LoadCounties(int? selectedId = null)
        {
            // Fetch counties for dropdown
            ViewBag.CountyList = new SelectList(
                _context.Counties.OrderBy(c => c.CountyName),
                "CountyId",
                "CountyName",
                selectedId
            );
        }

        private bool WardExists(int id)
        {
            return _context.Wards.Any(w => w.WardId == id);
        }
    }
}
