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
    public class ProjectDocumentsController : Controller
    {
        private readonly DevelopmentManagementSystemContext _context;

        public ProjectDocumentsController(DevelopmentManagementSystemContext context)
        {
            _context = context;
        }

        // GET: ProjectDocuments
        public async Task<IActionResult> Index()
        {
            var developmentManagementSystemContext = _context.ProjectDocuments.Include(p => p.Project);
            return View(await developmentManagementSystemContext.ToListAsync());
        }

        // GET: ProjectDocuments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectDocument = await _context.ProjectDocuments
                .Include(p => p.Project)
                .FirstOrDefaultAsync(m => m.DocumentId == id);
            if (projectDocument == null)
            {
                return NotFound();
            }

            return View(projectDocument);
        }

        // GET: ProjectDocuments/Create
        public IActionResult Create()
        {
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId");
            return View();
        }

        // POST: ProjectDocuments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DocumentId,ProjectId,Title,Description,DocumentType,FilePath,OriginalFileName,FileSize,UploadedBy,UploadDate,IsPublic")] ProjectDocument projectDocument)
        {
            if (ModelState.IsValid)
            {
                _context.Add(projectDocument);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId", projectDocument.ProjectId);
            return View(projectDocument);
        }

        // GET: ProjectDocuments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectDocument = await _context.ProjectDocuments.FindAsync(id);
            if (projectDocument == null)
            {
                return NotFound();
            }
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId", projectDocument.ProjectId);
            return View(projectDocument);
        }

        // POST: ProjectDocuments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DocumentId,ProjectId,Title,Description,DocumentType,FilePath,OriginalFileName,FileSize,UploadedBy,UploadDate,IsPublic")] ProjectDocument projectDocument)
        {
            if (id != projectDocument.DocumentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projectDocument);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjectDocumentExists(projectDocument.DocumentId))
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
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "ProjectId", projectDocument.ProjectId);
            return View(projectDocument);
        }

        // GET: ProjectDocuments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectDocument = await _context.ProjectDocuments
                .Include(p => p.Project)
                .FirstOrDefaultAsync(m => m.DocumentId == id);
            if (projectDocument == null)
            {
                return NotFound();
            }

            return View(projectDocument);
        }

        // POST: ProjectDocuments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projectDocument = await _context.ProjectDocuments.FindAsync(id);
            if (projectDocument != null)
            {
                _context.ProjectDocuments.Remove(projectDocument);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjectDocumentExists(int id)
        {
            return _context.ProjectDocuments.Any(e => e.DocumentId == id);
        }
    }
}
