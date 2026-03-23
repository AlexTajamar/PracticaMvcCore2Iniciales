using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2Iniciales.Extensions;
using PracticaMvcCore2Iniciales.Filters;
using PracticaMvcCore2Iniciales.Models;
using PracticaMvcCore2Iniciales.Repositories;
using System.Security.Claims;

namespace PracticaMvcCore2Iniciales.Controllers
{
    public class LibrosController : Controller
    {
        private RepositoryLibros repo;
        public LibrosController(RepositoryLibros repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Libros> libros = await this.repo.GetAllLibrosAsync();
            return View(libros);
        }

        public async Task<IActionResult> LibrosCategoria(int idgenero)
        {
            Generos genero = await this.repo.FindGeneroAsync(idgenero);

            ViewData["GENERO"] = genero;

            List<Libros> libros = await this.repo.GetLibrosPorGeneroAsync(idgenero);
            return View(libros);
        }

        public async Task<IActionResult> DetailsLibro(int id)
        {
            Libros libro = await this.repo.FindLibroAsync(id);
            return View(libro);
        }

        public IActionResult GuardarLibroCarrito(int idLibro, int? idgenero)
        {
            if (idLibro != null)
            {
                List<int> carrito;
                if (HttpContext.Session.GetObject<List<int>>("CARRITO") == null)
                {
                    carrito = new List<int>();
                }
                else
                {
                    carrito = HttpContext.Session.GetObject<List<int>>("CARRITO");
                }
                carrito.Add(idLibro);
                HttpContext.Session.SetObject("CARRITO", carrito);
            }
            if (idgenero != null)
            {
                return RedirectToAction("LibrosCategoria", "Libros", new { idgenero = idgenero });

            }
            else
            {
                return RedirectToAction("Index");
            }
        }
        
        public async Task<IActionResult> Carrito(int? idEliminar)
        {
            List<int> carrito = HttpContext.Session.GetObject<List<int>>("CARRITO");

            if (carrito == null)
            {
                return RedirectToAction("Index", "Libros");
            }
            else
            {
                if (idEliminar != null)
                {
                    carrito.Remove(idEliminar.Value);
                    HttpContext.Session.SetObject("CARRITO", carrito);
                }
                List<Libros> productos = await this.repo.GetCarritoAsync(carrito);
                return View(productos);
            }
        }

        [HttpPost]
             public async Task<IActionResult> Compra(List<int> carrito)
        {
            var idUsuarioClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (idUsuarioClaim == null)
            {
                return RedirectToAction("Login", "Managed");
            }
            int idUsuario = int.Parse(idUsuarioClaim.Value);

            int idventa = await repo.GetUltimoIdPedido();
            int idfactura = await repo.GetUltimaFactura() + 1;
            for (int i = 0; i < carrito.Count; i++)
            {
                int idProducto = carrito[i];
                idventa++;
                Pedido nuevaVenta = new Pedido()
                {
                    IdPedido = idventa,
                    IdFactura = idfactura,
                    Fecha = DateTime.Now,
                    IdLibro = idProducto,
                    IdUsuario = idUsuario,
                    Cantidad = 1
                };

                await repo.ComprarProducto(nuevaVenta);

            }
            HttpContext.Session.Remove("CARRITO");
            return RedirectToAction("PerfilUsuario", "Managed");
        }
        [AuthorizeLibros]
        public async Task<IActionResult> ComprasCliente(int idcliente)
        {
            List<VistaPedidos> pedidos = await this.repo.GetPedidosCliente(idcliente);

            return View(pedidos);
        }
    }
}
