using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering; // 👉 Needed for SelectList
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class PerformanceReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformanceReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PerformanceReview
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.PerformanceReviews
                .Include(r => r.Employee) // 👉 Include Employee navigation property if you have
                .ToListAsync();
            return View(reviews);
        }

        // GET: PerformanceReview/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.PerformanceReviews
                .Include(r => r.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null) return NotFound();

            return View(review);
        }

        // GET: PerformanceReview/Create
        public IActionResult Create()
        {
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "FullName"); // 👈 Assuming your Employee model has Id and FullName
            return View();
        }

        // POST: PerformanceReview/Create
        // POST: PerformanceReview/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,ReviewDate,Comments,Rating")] PerformanceReview review)
        {
            if (ModelState.IsValid)
            {
                // Set EmployeeName based on selected EmployeeId
                var employee = await _context.Employees.FindAsync(review.EmployeeId);
                if (employee != null)
                {
                    review.EmployeeName = employee.FullName; // 👈 assuming FullName property
                }

                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "FullName", review.EmployeeId);
            return View(review);
        }


        // GET: PerformanceReview/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.PerformanceReviews.FindAsync(id);
            if (review == null) return NotFound();

            ViewBag.Employees = new SelectList(_context.Employees, "Id", "FullName", review.EmployeeId);
            return View(review);
        }

        // POST: PerformanceReview/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EmployeeId,EmployeeName,ReviewDate,Comments,Rating")] PerformanceReview review)
        {
            if (id != review.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PerformanceReviewExists(review.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "FullName", review.EmployeeId);
            return View(review);
        }

        // GET: PerformanceReview/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.PerformanceReviews
                .Include(r => r.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null) return NotFound();

            return View(review);
        }

        // POST: PerformanceReview/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.PerformanceReviews.FindAsync(id);
            _context.PerformanceReviews.Remove(review);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PerformanceReviewExists(int id)
        {
            return _context.PerformanceReviews.Any(e => e.Id == id);
        }
    }
}
