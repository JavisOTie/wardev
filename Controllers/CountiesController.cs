using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wards.Models;

namespace wards.Controllers
{
    public class CountiesController : Controller
    {
        private readonly DevelopmentManagementSystemContext _context;

        public CountiesController(DevelopmentManagementSystemContext context)
        {
            _context = context;
        }

        // ===========================
        // INDEX
        // ===========================
        public async Task<IActionResult> Index()
        {
            var counties = await _context.Counties.ToListAsync();
            return View(counties);
        }

        // ===========================
        // DETAILS
        // ===========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var county = await _context.Counties
                .Include(c => c.Wards)   // Optional: Include related wards
                .Include(c => c.Projects) // Optional: Include related projects
                .FirstOrDefaultAsync(c => c.CountyId == id);

            if (county == null)
                return NotFound();

            return View(county);
        }

        // ===========================
        // CREATE (GET)
        // ===========================
        public IActionResult Create()
        {
            return View();
        }

        // ===========================
        // CREATE (POST)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CountyId,CountyName,CountyCode,Region,Population,IsActive")] County county)
        {
            if (!ModelState.IsValid)
                return View(county);

            try
            {
                _context.Add(county);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
                ModelState.AddModelError("", "An error occurred while creating the county.");
                return View(county);
            }
        }

        // ===========================
        // EDIT (GET)
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var county = await _context.Counties.FindAsync(id);
            if (county == null)
                return NotFound();

            return View(county);
        }

        // ===========================
        // EDIT (POST)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CountyId,CountyName,CountyCode,Region,Population,IsActive")] County county)
        {
            if (id != county.CountyId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(county);

            try
            {
                _context.Update(county);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CountyExists(county.CountyId))
                    return NotFound();
                else
                    throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
                ModelState.AddModelError("", "An error occurred while updating the county.");
                return View(county);
            }
        }

        // ===========================
        // DELETE (GET)
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var county = await _context.Counties
                .FirstOrDefaultAsync(c => c.CountyId == id);

            if (county == null)
                return NotFound();

            return View(county);
        }

        // ===========================
        // DELETE (POST)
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
        // HELPER
        // ===========================
        private bool CountyExists(int id)
        {
            return _context.Counties.Any(c => c.CountyId == id);
        }
    }
}
