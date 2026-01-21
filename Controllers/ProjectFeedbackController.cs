using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projo.Data;
using Projo.Models;

namespace Projo.Controllers
{
    public class ProjectFeedbackController : Controller
    {
        private readonly ProjoDbContext _context;

        public ProjectFeedbackController(ProjoDbContext context)
        {
            _context = context;
        }

        // =========================
        // INDEX: List all feedbacks
        // =========================
        public async Task<IActionResult> Index()
        {
            var feedbacks = await _context.ProjectFeedbacks
                .Include(f => f.Project)
                .OrderByDescending(f => f.SubmissionDate)
                .ToListAsync();

            return View(feedbacks);
        }

        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var feedback = await _context.ProjectFeedbacks
                .Include(f => f.Project)
                .FirstOrDefaultAsync(f => f.FeedbackId == id);

            if (feedback == null) return NotFound();

            return View(feedback);
        }

        // =========================
        // CREATE (GET)
        // =========================
        public IActionResult Create()
        {
            LoadProjects();
            return View();
        }

        // =========================
        // CREATE (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectFeedback feedback)
        {
            if (ModelState.IsValid)
            {
                feedback.SubmissionDate = DateTime.Now;
                _context.ProjectFeedbacks.Add(feedback);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadProjects(feedback.ProjectId);
            return View(feedback);
        }

        // =========================
        // EDIT (GET)
        // =========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var feedback = await _context.ProjectFeedbacks.FindAsync(id);
            if (feedback == null) return NotFound();

            LoadProjects(feedback.ProjectId);
            return View(feedback);
        }

        // =========================
        // EDIT (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectFeedback feedback)
        {
            if (id != feedback.FeedbackId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(feedback);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeedbackExists(feedback.FeedbackId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadProjects(feedback.ProjectId);
            return View(feedback);
        }

        // =========================
        // DELETE (GET)
        // =========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var feedback = await _context.ProjectFeedbacks
                .Include(f => f.Project)
                .FirstOrDefaultAsync(f => f.FeedbackId == id);

            if (feedback == null) return NotFound();

            return View(feedback);
        }

        // =========================
        // DELETE (POST)
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var feedback = await _context.ProjectFeedbacks.FindAsync(id);
            if (feedback != null)
            {
                _context.ProjectFeedbacks.Remove(feedback);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // Helper Methods
        // =========================
        private void LoadProjects(int? selectedProjectId = null)
        {
            ViewBag.ProjectId = new SelectList(
                _context.Projects.OrderBy(p => p.ProjectName),
                "ProjectId",
                "ProjectName",
                selectedProjectId
            );
        }

        private bool FeedbackExists(int id)
        {
            return _context.ProjectFeedbacks.Any(f => f.FeedbackId == id);
        }
    }
}
