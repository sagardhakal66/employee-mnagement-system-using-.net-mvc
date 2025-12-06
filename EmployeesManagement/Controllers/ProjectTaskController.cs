using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmployeesManagement.Controllers
{
    public class ProjectTaskController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectTaskController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tasks = _context.ProjectTasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo);
            return View(await tasks.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Projects = new SelectList(_context.Projects, "Id", "Name");
            ViewBag.Users = new SelectList(_context.Users, "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectTask task)
        {
            if (ModelState.IsValid)
            {
                _context.ProjectTasks.Add(task);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Projects = new SelectList(_context.Projects, "Id", "Name", task.ProjectId);
            ViewBag.Users = new SelectList(_context.Users, "Id", "FullName", task.AssignedToId);
            return View(task);
        }
    }
}
