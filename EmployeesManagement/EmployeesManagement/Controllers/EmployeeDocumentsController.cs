using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeesManagement.Controllers
{
    public class EmployeeDocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeeDocumentsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var documents = _context.EmployeeDocuments.Include(d => d.Employee).ToList();
            return View(documents);
        }

        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FirstName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDocument doc, IFormFile uploadFile)
        {
            if (uploadFile != null && uploadFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid() + Path.GetExtension(uploadFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await uploadFile.CopyToAsync(stream);
                }

                doc.FilePath = uniqueFileName;
                doc.UploadedDate = DateTime.Now;

                _context.EmployeeDocuments.Add(doc);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FirstName", doc.EmployeeId);
            return View(doc);
        }

        public IActionResult Download(int id)
        {
            var doc = _context.EmployeeDocuments.FirstOrDefault(d => d.Id == id);
            if (doc == null || string.IsNullOrEmpty(doc.FilePath))
                return NotFound();

            string filePath = Path.Combine(_env.WebRootPath, "uploads", doc.FilePath);
            string contentType = "application/octet-stream";

            return PhysicalFile(filePath, contentType, doc.DocumentName ?? doc.FilePath);
        }

        public IActionResult Delete(int id)
        {
            var doc = _context.EmployeeDocuments.Find(id);
            if (doc != null)
            {
                _context.EmployeeDocuments.Remove(doc);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
