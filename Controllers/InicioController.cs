using Microsoft.AspNetCore.Mvc;

namespace SalarioPlus.Controllers
{
    public class InicioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
