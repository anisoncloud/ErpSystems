using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.SuperAdmin.Presentation.Controllers
{
    public class ModulesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
