using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class EAttendancesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EAttendancesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EAttendances
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.EAttendances.Include(e => e.Employee);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: EAttendances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var eAttendance = await _context.EAttendances
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eAttendance == null) return NotFound();

            return View(eAttendance);
        }

        // GET: EAttendances/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            return View();
        }

        // POST: EAttendances/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EmployeeId,Date,InTime,OutTime,IsPresent")] EAttendance eAttendance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eAttendance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", eAttendance.EmployeeId);
            return View(eAttendance);
        }

        // GET: EAttendances/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var eAttendance = await _context.EAttendances.FindAsync(id);
            if (eAttendance == null) return NotFound();

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", eAttendance.EmployeeId);
            return View(eAttendance);
        }

        // POST: EAttendances/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EmployeeId,Date,InTime,OutTime,IsPresent")] EAttendance eAttendance)
        {
            if (id != eAttendance.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eAttendance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EAttendanceExists(eAttendance.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", eAttendance.EmployeeId);
            return View(eAttendance);
        }

        // GET: EAttendances/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var eAttendance = await _context.EAttendances
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eAttendance == null) return NotFound();

            return View(eAttendance);
        }

        // POST: EAttendances/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eAttendance = await _context.EAttendances.FindAsync(id);
            if (eAttendance != null)
            {
                _context.EAttendances.Remove(eAttendance);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EAttendanceExists(int id)
        {
            return _context.EAttendances.Any(e => e.Id == id);
        }
    }
}
