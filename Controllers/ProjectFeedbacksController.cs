using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using wards.Models;

namespace wards.Controllers
{
    public class ProjectFeedbacksController : Controller
    {
        private readonly DevelopmentManagementSystemContext _context;

        public ProjectFeedbacksController(DevelopmentManagementSystemContext context)
        {
            _context = context;
        }

        // GET: ProjectFeedbacks
        public async Task<IActionResult> Index()
        {
            var developmentManagementSystemContext = _context.ProjectFeedbacks.Include(p => p.Project);
            return View(await developmentManagementSystemContext.ToListAsync());
        }

        // GET: ProjectFeedbacks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectFeedback = await _context.ProjectFeedbacks
                .Include(p => p.Project)
                .FirstOrDefaultAsync(m => m.FeedbackId == id);
            if (projectFeedback == null)
            {
                return NotFound();
            }

            return View(projectFeedback);
        }

        // GET: ProjectFeedbacks/Create
        public IActionResult Create()
        {
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId");
            return View();
        }

        // POST: ProjectFeedbacks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FeedbackId,ProjectId,UserName,UserEmail,UserPhone,FeedbackText,ObservedStatus,IsComplete,PercentageComplete,DateVisited,LocationDetails,SubmissionDate,IsApproved")] ProjectFeedback projectFeedback)
        {
            if (ModelState.IsValid)
            {
                _context.Add(projectFeedback);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId", projectFeedback.ProjectId);
            return View(projectFeedback);
        }

        // GET: ProjectFeedbacks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectFeedback = await _context.ProjectFeedbacks.FindAsync(id);
            if (projectFeedback == null)
            {
                return NotFound();
            }
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId", projectFeedback.ProjectId);
            return View(projectFeedback);
        }

        // POST: ProjectFeedbacks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FeedbackId,ProjectId,UserName,UserEmail,UserPhone,FeedbackText,ObservedStatus,IsComplete,PercentageComplete,DateVisited,LocationDetails,SubmissionDate,IsApproved")] ProjectFeedback projectFeedback)
        {
            if (id != projectFeedback.FeedbackId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projectFeedback);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjectFeedbackExists(projectFeedback.FeedbackId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId", projectFeedback.ProjectId);
            return View(projectFeedback);
        }

        // GET: ProjectFeedbacks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectFeedback = await _context.ProjectFeedbacks
                .Include(p => p.Project)
                .FirstOrDefaultAsync(m => m.FeedbackId == id);
            if (projectFeedback == null)
            {
                return NotFound();
            }

            return View(projectFeedback);
        }

        // POST: ProjectFeedbacks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projectFeedback = await _context.ProjectFeedbacks.FindAsync(id);
            if (projectFeedback != null)
            {
                _context.ProjectFeedbacks.Remove(projectFeedback);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjectFeedbackExists(int id)
        {
            return _context.ProjectFeedbacks.Any(e => e.FeedbackId == id);
        }
    }
}
