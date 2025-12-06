using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmployeesManagement.Controllers
{
    public class ProjectController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Project
        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects.Include(p => p.ProjectTasks).ToListAsync();
            return View(projects);
        }
        // GET: Project/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Projects == null)
            {
                return NotFound();
            }

            var project = await _context.Projects
                .Include(p => p.ProjectTasks)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // GET: Project/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Project/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Projects.Add(project); // Add the project to the DbContext
                    await _context.SaveChangesAsync(); // Save the project to the database
                    return RedirectToAction(nameof(Index)); // Redirect to the project index page
                }
                catch (DbUpdateException)
                {
                    // Handle any database errors here (e.g., duplicate data, foreign key violations)
                    ModelState.AddModelError("", "There was an error saving the project. Please try again.");
                }
            }

            // If the model state is invalid, return to the form with the model's current data
            return View(project);
        }
    }
}
