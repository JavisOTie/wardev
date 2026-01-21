using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projo.Data;
using Projo.Models;

namespace Projo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProjoDbContext _context;

        public HomeController(ProjoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Cards
            ViewBag.TotalProjects = await _context.Projects.CountAsync();
            ViewBag.ActiveProjects = await _context.Projects.Where(p => p.IsActive).CountAsync();
            ViewBag.CompletedProjects = await _context.Projects.Where(p => p.Status == "Completed").CountAsync();
            ViewBag.OngoingProjects = await _context.Projects.Where(p => p.Status != "Completed").CountAsync();

            // Pie Chart: Project Status Distribution
            var statusDistribution = await _context.Projects
                .GroupBy(p => p.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();
            ViewBag.ProjectStatusData = statusDistribution;

            // Line Chart: Projects by Financial Year
            var projectsByYear = await _context.Projects
                .GroupBy(p => p.FinancialYear)
                .Select(g => new { Year = g.Key, Count = g.Count() })
                .OrderBy(x => x.Year)
                .ToListAsync();
            ViewBag.ProjectsByYear = projectsByYear;

            // Table: Top Active Projects
            ViewBag.TopActiveProjects = await _context.Projects
                .Include(p => p.County)
                .Include(p => p.Ward)
                .Include(p => p.Sector)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}
