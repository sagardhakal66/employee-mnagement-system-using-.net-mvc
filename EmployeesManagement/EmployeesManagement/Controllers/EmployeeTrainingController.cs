using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace EmployeesManagement.Controllers
{
    public class EmployeeTrainingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeeTrainingController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var trainings = _context.EmployeeTrainings.Include(e => e.Employee).Include(e => e.TrainingProgram);
            return View(await trainings.ToListAsync());
        }

        public IActionResult Enroll()
        {
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "FullName");
            ViewBag.Programs = new SelectList(_context.TrainingPrograms, "Id", "Title");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Enroll(EmployeeTraining model)
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MarkCompleted(int id)
        {
            var training = await _context.EmployeeTrainings.FindAsync(id);
            training.IsCompleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UploadCertificate(int id)
        {
            var training = await _context.EmployeeTrainings.FindAsync(id);
            return View(training);
        }

        [HttpPost]
        public async Task<IActionResult> UploadCertificate(int id, IFormFile certificateFile)
        {
            var training = await _context.EmployeeTrainings.FindAsync(id);

            if (certificateFile != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "certificates");
                Directory.CreateDirectory(uploadsFolder);
                var fileName = Guid.NewGuid() + Path.GetExtension(certificateFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await certificateFile.CopyToAsync(stream);
                }

                training.CertificatePath = "/certificates/" + fileName;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }

}
