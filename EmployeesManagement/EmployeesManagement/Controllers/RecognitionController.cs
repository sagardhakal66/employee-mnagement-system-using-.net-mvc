using Microsoft.AspNetCore.Mvc;
using EmployeesManagement.Models;
using EmployeesManagement.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeesManagement.Controllers
{
    public class RecognitionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecognitionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Recognitions
        public IActionResult Index()
        {
            var recognitions = _context.Recognitions
                .Include(r => r.Employee)
                .ToList();
            return View(recognitions);
        }

        // GET: Recognitions/Create
        public IActionResult Create()
        {
            ViewBag.EmployeeId = new SelectList(_context.Employees
                .Select(e => new { e.Id, FullName = e.FirstName + " " + e.LastName }),
                "Id", "FullName");
            return View();
        }

        // POST: Recognitions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Recognition recognition)
        {
            if (ModelState.IsValid)
            {
                _context.Recognitions.Add(recognition);
                _context.SaveChanges();

                var employeePoints = _context.RewardPoints
                    .FirstOrDefault(rp => rp.EmployeeId == recognition.EmployeeId);

                if (employeePoints == null)
                {
                    employeePoints = new RewardPoints
                    {
                        EmployeeId = recognition.EmployeeId,
                        Points = recognition.RewardPoints
                    };
                    _context.RewardPoints.Add(employeePoints);
                }
                else
                {
                    employeePoints.Points += recognition.RewardPoints;
                }

                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EmployeeId = new SelectList(_context.Employees
                .Select(e => new { e.Id, FullName = e.FirstName + " " + e.LastName }),
                "Id", "FullName", recognition.EmployeeId);
            return View(recognition);
        }

        // GET: Recognitions/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var recognition = _context.Recognitions
                .Include(r => r.Employee)
                .FirstOrDefault(r => r.Id == id);

            if (recognition == null) return NotFound();

            return View(recognition);
        }

        // GET: Recognitions/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var recognition = _context.Recognitions.Find(id);
            if (recognition == null) return NotFound();

            ViewBag.EmployeeId = new SelectList(_context.Employees
                .Select(e => new { e.Id, FullName = e.FirstName + " " + e.LastName }),
                "Id", "FullName", recognition.EmployeeId);
            return View(recognition);
        }

        // POST: Recognitions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Recognition recognition)
        {
            if (id != recognition.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recognition);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Recognitions.Any(e => e.Id == recognition.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EmployeeId = new SelectList(_context.Employees
                .Select(e => new { e.Id, FullName = e.FirstName + " " + e.LastName }),
                "Id", "FullName", recognition.EmployeeId);
            return View(recognition);
        }

        // GET: Recognitions/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var recognition = _context.Recognitions
                .Include(r => r.Employee)
                .FirstOrDefault(m => m.Id == id);

            if (recognition == null) return NotFound();

            return View(recognition);
        }

        // POST: Recognitions/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var recognition = _context.Recognitions.Find(id);
            if (recognition != null)
            {
                _context.Recognitions.Remove(recognition);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
