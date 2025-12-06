using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeesManagement.Controllers
{
    public class AssetAssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssetAssignmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var assignments = _context.AssetAssignments
                .Include(a => a.Employee)
                .Include(a => a.Asset);
            return View(await assignments.ToListAsync());
        }

        public IActionResult Assign()
        {
            ViewBag.Employees = _context.Employees.ToList();
            ViewBag.Assets = _context.Assets.Where(a => a.Status == "Available").ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Assign(AssetAssignment model)
        {
            if (ModelState.IsValid)
            {
                model.AssignedDate = DateTime.Now;
                _context.AssetAssignments.Add(model);

                var asset = await _context.Assets.FindAsync(model.AssetId);
                asset.Status = "Assigned";

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Employees = _context.Employees.ToList();
            ViewBag.Assets = _context.Assets.Where(a => a.Status == "Available").ToList();
            return View(model);
        }

        public async Task<IActionResult> Return(int id)
        {
            var assignment = await _context.AssetAssignments.FindAsync(id);
            assignment.ReturnedDate = DateTime.Now;

            var asset = await _context.Assets.FindAsync(assignment.AssetId);
            asset.Status = "Returned";

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
