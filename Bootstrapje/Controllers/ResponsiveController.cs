using Microsoft.AspNetCore.Mvc;

namespace Bootstrapje.Controllers
{
    public class ResponsiveController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
