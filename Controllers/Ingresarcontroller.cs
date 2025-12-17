using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SalarioPlus.Controllers
{
    public class LoginController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public LoginController(BdSalarioplusContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string? nit, string? contrasena)
        {
            nit = nit?.Trim();

            if (string.IsNullOrWhiteSpace(nit) || string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Debes ingresar el NIT y la contraseña.";
                return View();
            }

            var empresa = await _context.Empresas
                .FirstOrDefaultAsync(e => e.Nit == nit);

            if (empresa == null)
            {
                ViewBag.Error = "El NIT es incorrecto o la empresa no existe.";
                return View();
            }

            byte[] inputHash;
            using (var sha256 = SHA256.Create())
            {
                var inputBytes = Encoding.UTF8.GetBytes(contrasena!);
                inputHash = sha256.ComputeHash(inputBytes);
            }

            if (!inputHash.SequenceEqual(empresa.ContrasenaEmpresa))
            {
                ViewBag.Error = "Contraseña incorrecta.";
                return View();
            }

            HttpContext.Session.SetInt32("IdEmpresa", empresa.Idempresa);

            return RedirectToAction("Index", "Inicio");
        }
    }
}
