using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class EmpSalariesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmpSalariesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EmpSalaries
        public async Task<IActionResult> Index()
        {
            var salaries = _context.EmpSalaries.Include(e => e.Employee);
            return View(await salaries.ToListAsync());
        }

        // GET: EmpSalaries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var salary = await _context.EmpSalaries
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (salary == null) return NotFound();

            return View(salary);
        }

        // GET: EmpSalaries/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName"); // Adjust 'FullName'
            return View();
        }

        // POST: EmpSalaries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmpSalary empSalary)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empSalary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", empSalary.EmployeeId);
            return View(empSalary);
        }

        // GET: EmpSalaries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var empSalary = await _context.EmpSalaries.FindAsync(id);
            if (empSalary == null) return NotFound();

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", empSalary.EmployeeId);
            return View(empSalary);
        }

        // POST: EmpSalaries/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmpSalary empSalary)
        {
            if (id != empSalary.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empSalary);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpSalaryExists(empSalary.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", empSalary.EmployeeId);
            return View(empSalary);
        }

        // GET: EmpSalaries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var empSalary = await _context.EmpSalaries
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (empSalary == null) return NotFound();

            return View(empSalary);
        }

        // POST: EmpSalaries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empSalary = await _context.EmpSalaries.FindAsync(id);
            if (empSalary != null)
            {
                _context.EmpSalaries.Remove(empSalary);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EmpSalaryExists(int id)
        {
            return _context.EmpSalaries.Any(e => e.Id == id);
        }
    }
}
