using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projo.Data;
using Projo.Models;

namespace Projo.Controllers
{
    public class ProjectDocumentsController : Controller
    {
        private readonly ProjoDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProjectDocumentsController(ProjoDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // =========================
        // INDEX: List all documents
        // =========================
        public async Task<IActionResult> Index()
        {
            var documents = await _context.ProjectDocuments
                .Include(d => d.Project)
                .OrderByDescending(d => d.UploadDate)
                .ToListAsync();
            return View(documents);
        }

        // =========================
        // DETAILS: Show document info
        // =========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var doc = await _context.ProjectDocuments
                .Include(d => d.Project)
                .FirstOrDefaultAsync(d => d.DocumentId == id);

            if (doc == null) return NotFound();

            return View(doc);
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
        public async Task<IActionResult> Create(ProjectDocument doc, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                if (file != null && IsValidFile(file))
                {
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                    var filePath = Path.Combine(uploads, fileName);
                    using (var fs = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(fs);
                    }

                    // Save file info in DB
                    doc.FilePath = "/uploads/" + fileName; // relative path for download
                    doc.OriginalFileName = file.FileName;
                    doc.FileSize = file.Length;
                    doc.UploadDate = DateTime.Now;

                    _context.ProjectDocuments.Add(doc);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("File", "Invalid file type or missing file.");
                }
            }

            LoadProjects(doc.ProjectId);
            return View(doc);
        }

        // =========================
        // EDIT (GET)
        // =========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var doc = await _context.ProjectDocuments.FindAsync(id);
            if (doc == null) return NotFound();

            LoadProjects(doc.ProjectId);
            return View(doc);
        }

        // =========================
        // EDIT (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectDocument doc, IFormFile? file)
        {
            if (id != doc.DocumentId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (file != null && IsValidFile(file))
                    {
                        // Delete old file
                        if (!string.IsNullOrEmpty(doc.FilePath))
                        {
                            var oldFile = Path.Combine(_env.WebRootPath, doc.FilePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFile)) System.IO.File.Delete(oldFile);
                        }

                        // Save new file
                        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                        var uploads = Path.Combine(_env.WebRootPath, "uploads");
                        if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                        var filePath = Path.Combine(uploads, fileName);
                        using (var fs = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fs);
                        }

                        doc.FilePath = "/uploads/" + fileName;
                        doc.OriginalFileName = file.FileName;
                        doc.FileSize = file.Length;
                        doc.UploadDate = DateTime.Now;
                    }

                    _context.Update(doc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentExists(doc.DocumentId)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            LoadProjects(doc.ProjectId);
            return View(doc);
        }

        // =========================
        // DELETE (GET)
        // =========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var doc = await _context.ProjectDocuments
                .Include(d => d.Project)
                .FirstOrDefaultAsync(d => d.DocumentId == id);

            if (doc == null) return NotFound();

            return View(doc);
        }

        // =========================
        // DELETE (POST)
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doc = await _context.ProjectDocuments.FindAsync(id);
            if (doc != null)
            {
                // Delete physical file
                if (!string.IsNullOrEmpty(doc.FilePath))
                {
                    var filePath = Path.Combine(_env.WebRootPath, doc.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                }

                _context.ProjectDocuments.Remove(doc);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DOWNLOAD
        // =========================
        public IActionResult Download(int id)
        {
            var doc = _context.ProjectDocuments.Find(id);
            if (doc == null || string.IsNullOrEmpty(doc.FilePath))
                return NotFound();

            var path = Path.Combine(_env.WebRootPath, doc.FilePath.TrimStart('/'));
            if (!System.IO.File.Exists(path)) return NotFound();

            return PhysicalFile(path, "application/octet-stream", doc.OriginalFileName);
        }

        // =========================
        // HELPER METHODS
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

        private bool DocumentExists(int id)
        {
            return _context.ProjectDocuments.Any(d => d.DocumentId == id);
        }

        private bool IsValidFile(IFormFile file)
        {
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".png", ".jpg", ".jpeg", ".gif", ".mp4", ".mp3", ".txt" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension);
        }
    }
}
