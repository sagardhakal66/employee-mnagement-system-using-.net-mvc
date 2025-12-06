using Microsoft.AspNetCore.Mvc;
using EmployeesManagement.Data;
using EmployeesManagement.Models;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;

namespace EmployeesManagement.Controllers
{
    public class HolidayController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HolidayController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var holidays = await _context.Holidays.ToListAsync();
            return View(holidays);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Holiday holiday)
        {
            if (ModelState.IsValid)
            {
                _context.Holidays.Add(holiday);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(holiday);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null)
                return NotFound();

            return View(holiday);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Holiday holiday)
        {
            if (ModelState.IsValid)
            {
                _context.Update(holiday);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(holiday);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null)
                return NotFound();

            _context.Holidays.Remove(holiday);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ======= Export to Excel =======
        public async Task<IActionResult> ExportToExcel()
        {
            var holidays = await _context.Holidays.ToListAsync();

            // Set EPPlus LicenseContext for NonCommercial use
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Holidays");

                // Headers
                worksheet.Cells[1, 1].Value = "Holiday Name";
                worksheet.Cells[1, 2].Value = "Date";
                worksheet.Cells[1, 3].Value = "Region";
                worksheet.Cells[1, 4].Value = "Description";

                // Data rows
                for (int i = 0; i < holidays.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = holidays[i].HolidayName;
                    worksheet.Cells[i + 2, 2].Value = holidays[i].Date.ToString("yyyy-MM-dd");
                    worksheet.Cells[i + 2, 3].Value = holidays[i].Region;
                    worksheet.Cells[i + 2, 4].Value = holidays[i].Description;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string fileName = $"HolidayList_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        // ======= Import from Excel =======
        [HttpPost]
        public async Task<IActionResult> ImportFromExcel(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                // Set EPPlus LicenseContext for NonCommercial use
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var holiday = new Holiday
                            {
                                HolidayName = worksheet.Cells[row, 1].Text,
                                Date = DateTime.Parse(worksheet.Cells[row, 2].Text),
                                Region = worksheet.Cells[row, 3].Text,
                                Description = worksheet.Cells[row, 4].Text
                            };
                            _context.Holidays.Add(holiday);
                        }

                        await _context.SaveChangesAsync();
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
