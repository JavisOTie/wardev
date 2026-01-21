using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projo.Data;
using Projo.Models;

namespace Projo.Controllers
{
    public class ProjectController : Controller
    {
        private readonly ProjoDbContext _context;

        public ProjectController(ProjoDbContext context)
        {
            _context = context;
        }

        // =========================
        // INDEX: List all projects
        // =========================
        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects
                .Include(p => p.County)
                .Include(p => p.Ward)
                .Include(p => p.Sector)
                .ToListAsync();

            return View(projects);
        }

        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects
                .Include(p => p.County)
                .Include(p => p.Ward)
                .Include(p => p.Sector)
                .Include(p => p.Feedbacks)
                .Include(p => p.Documents)
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null) return NotFound();

            return View(project);
        }

        // =========================
        // CREATE (GET)
        // =========================
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // =========================
        // CREATE (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                project.CreatedDate = DateTime.Now;
                project.UpdatedDate = DateTime.Now;

                _context.Projects.Add(project);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(project.CountyId, project.WardId, project.SectorId);
            return View(project);
        }

        // =========================
        // EDIT (GET)
        // =========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            LoadDropdowns(project.CountyId, project.WardId, project.SectorId);
            return View(project);
        }

        // =========================
        // EDIT (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.ProjectId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    project.UpdatedDate = DateTime.Now;
                    _context.Update(project);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjectExists(project.ProjectId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(project.CountyId, project.WardId, project.SectorId);
            return View(project);
        }

        // =========================
        // DELETE (GET)
        // =========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects
                .Include(p => p.County)
                .Include(p => p.Ward)
                .Include(p => p.Sector)
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null) return NotFound();

            return View(project);
        }

        // =========================
        // DELETE (POST)
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // Helper Methods
        // =========================
        private void LoadDropdowns(int? countyId = null, int? wardId = null, int? sectorId = null)
        {
            ViewBag.CountyId = new SelectList(_context.Counties.Where(c => c.IsActive), "CountyId", "CountyName", countyId);
            ViewBag.WardId = new SelectList(_context.Wards.Where(w => w.IsActive), "WardId", "WardName", wardId);
            ViewBag.SectorId = new SelectList(_context.Sectors.Where(s => s.IsActive), "SectorId", "SectorName", sectorId);
        }

        private bool ProjectExists(int id)
        {
            return _context.Projects.Any(e => e.ProjectId == id);
        }
    }
}
