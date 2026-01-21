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
    public class ProjectsController : Controller
    {
        private readonly DevelopmentManagementSystemContext _context;

        public ProjectsController(DevelopmentManagementSystemContext context)
        {
            _context = context;
        }

        // GET: Projects
        public async Task<IActionResult> Index()
        {
            var developmentManagementSystemContext = _context.Projects.Include(p => p.County).Include(p => p.Sector).Include(p => p.Ward);
            return View(await developmentManagementSystemContext.ToListAsync());
        }

        // GET: Projects/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var project = await _context.Projects
                .Include(p => p.County)
                .Include(p => p.Sector)
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(m => m.ProjectId == id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // GET: Projects/Create
        public IActionResult Create()
        {
            ViewData["CountyId"] = new SelectList(_context.Counties, "CountyId", "CountyId");
            ViewData["SectorId"] = new SelectList(_context.Sectors, "SectorId", "SectorId");
            ViewData["WardId"] = new SelectList(_context.Wards, "WardId", "WardId");
            return View();
        }

        // POST: Projects/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProjectId,ProjectName,SectorId,CountyId,WardId,FinancialYear,ProjectCost,CostIncurred,CommencementDate,ExpectedCompletionDate,ActualCompletionDate,Status,FundingSource,Remarks,CreatedDate,UpdatedDate,IsActive")] Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Add(project);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CountyId"] = new SelectList(_context.Counties, "CountyId", "CountyId", project.CountyId);
            ViewData["SectorId"] = new SelectList(_context.Sectors, "SectorId", "SectorId", project.SectorId);
            ViewData["WardId"] = new SelectList(_context.Wards, "WardId", "WardId", project.WardId);
            return View(project);
        }

        // GET: Projects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            ViewData["CountyId"] = new SelectList(_context.Counties, "CountyId", "CountyId", project.CountyId);
            ViewData["SectorId"] = new SelectList(_context.Sectors, "SectorId", "SectorId", project.SectorId);
            ViewData["WardId"] = new SelectList(_context.Wards, "WardId", "WardId", project.WardId);
            return View(project);
        }

        // POST: Projects/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProjectId,ProjectName,SectorId,CountyId,WardId,FinancialYear,ProjectCost,CostIncurred,CommencementDate,ExpectedCompletionDate,ActualCompletionDate,Status,FundingSource,Remarks,CreatedDate,UpdatedDate,IsActive")] Project project)
        {
            if (id != project.ProjectId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(project);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjectExists(project.ProjectId))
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
            ViewData["CountyId"] = new SelectList(_context.Counties, "CountyId", "CountyId", project.CountyId);
            ViewData["SectorId"] = new SelectList(_context.Sectors, "SectorId", "SectorId", project.SectorId);
            ViewData["WardId"] = new SelectList(_context.Wards, "WardId", "WardId", project.WardId);
            return View(project);
        }

        // GET: Projects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var project = await _context.Projects
                .Include(p => p.County)
                .Include(p => p.Sector)
                .Include(p => p.Ward)
                .FirstOrDefaultAsync(m => m.ProjectId == id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // POST: Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjectExists(int id)
        {
            return _context.Projects.Any(e => e.ProjectId == id);
        }
    }
}
