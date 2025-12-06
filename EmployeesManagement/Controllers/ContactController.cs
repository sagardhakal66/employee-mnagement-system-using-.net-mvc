using Microsoft.AspNetCore.Mvc;

namespace EmployeesManagement.Controllers
{
    public class ContactController : Controller
    {
        // Action to display the contact form
        public IActionResult Index()
        {
            return View();
        }

        // Action to handle form submission
        [HttpPost]
        public IActionResult SubmitContactForm(string fullName, string email, string phoneNumber, string address)
        {
            // Logic for processing the form (e.g., saving to a database, sending an email, etc.)
            ViewData["Message"] = "Thank you for contacting us! We will get back to you soon.";
            return View("Index");
        }
    }

}
