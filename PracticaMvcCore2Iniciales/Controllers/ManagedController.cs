using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2Iniciales.Extensions;
using PracticaMvcCore2Iniciales.Filters;
using PracticaMvcCore2Iniciales.Models;
using PracticaMvcCore2Iniciales.Repositories;
using System.Security.Claims;

namespace PreparacionExamenMvc2.Controllers
{
    public class ManagedController : Controller
    {
        private RepositoryLibros repo;

        public ManagedController(RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            List<int> carrito = HttpContext.Session.GetObject<List<int>>("CARRITO");

            var usuario = await repo.GetUsuariosAsync();
            var user = usuario.FirstOrDefault(u => u.Email == email && u.Pass == password);

            if (user == null)
            {
                ViewData["MENSAJE"] = "Credenciales incorrectas";
                return View();
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Nombre),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            string controller = "Libros";
            string action = "Index";

            if(carrito != null && carrito.Count > 0)
            {
                controller = "Managed";
                action = "ComprasCliente";
            }

            if (TempData["controller"] != null && TempData["action"] != null)
            {
                controller = TempData["controller"].ToString();
                action = TempData["action"].ToString();
            }

            return RedirectToAction(action, controller);
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("CARRITO");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Libros");
        }

        [AuthorizeLibros]
        public async Task<IActionResult> PerfilUsuario()
        {
            var idClienteClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            int idCliente = int.Parse(idClienteClaim.Value);
            Usuarios cliente = await repo.FindUsuarioByIdAsync(idCliente);
            return View(cliente);
        }

        public async Task<IActionResult> ComprasCliente()
        {
            var idUsuarioClaim = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            List<VistaPedidos> pedidos = await this.repo.GetPedidosCliente(idUsuarioClaim);

            return View(pedidos);
        }
    }
}
