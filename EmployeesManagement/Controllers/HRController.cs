using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "HRManager")]
public class HRController : Controller
{
    public IActionResult Dashboard()
    {
        return View();
    }
}
