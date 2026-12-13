using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DentalFlow.Data;
using DentalFlow.Models;
using System.Security.Cryptography;
using System.Text;

namespace DentalFlow.Controllers
{
    public class AccountController : Controller
    {
        private readonly DentalFlowContext _context;

        public AccountController(DentalFlowContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            
            if (user != null && user.PasswordHash == HashPassword(password))
            {
                // Aquí iría la lógica de sesión (CookieAuthentication). 
                // Para el alcance académico, redirigimos al panel principal.
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("Username", user.Username);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}