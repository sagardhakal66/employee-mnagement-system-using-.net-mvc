using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeesManagement.Controllers
{
    public class EmployeeBenefitsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeBenefitsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EmployeeBenefits
        public async Task<IActionResult> Index()
        {
            var benefits = _context.EmployeeBenefits.Include(e => e.Employee);
            return View(await benefits.ToListAsync());
        }

        // GET: EmployeeBenefits/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var benefit = await _context.EmployeeBenefits
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (benefit == null) return NotFound();

            return View(benefit);
        }

        // GET: EmployeeBenefits/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            return View();
        }

        // POST: EmployeeBenefits/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeBenefit benefit)
        {
            if (ModelState.IsValid)
            {
                _context.Add(benefit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", benefit.EmployeeId);
            return View(benefit);
        }

        // GET: EmployeeBenefits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var benefit = await _context.EmployeeBenefits.FindAsync(id);
            if (benefit == null) return NotFound();

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", benefit.EmployeeId);
            return View(benefit);
        }

        // POST: EmployeeBenefits/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeBenefit benefit)
        {
            if (id != benefit.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(benefit);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.EmployeeBenefits.Any(e => e.Id == benefit.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", benefit.EmployeeId);
            return View(benefit);
        }

        // GET: EmployeeBenefits/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var benefit = await _context.EmployeeBenefits
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (benefit == null) return NotFound();

            return View(benefit);
        }

        // POST: EmployeeBenefits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var benefit = await _context.EmployeeBenefits.FindAsync(id);
            _context.EmployeeBenefits.Remove(benefit);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
