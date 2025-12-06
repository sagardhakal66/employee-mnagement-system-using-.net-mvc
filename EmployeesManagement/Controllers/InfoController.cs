using Microsoft.AspNetCore.Mvc;

namespace EmployeesManagement.Controllers
{
    public class InfoController : Controller
    {
        // Action to display the Privacy Policy page
        public IActionResult Privacy()
        {
            return View();
        }

        // Action to display the About Us page
        public IActionResult About()
        {
            return View();
        }
    }

}
