using Microsoft.AspNetCore.Mvc;

namespace StudentInformationPortal.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
    }
}
