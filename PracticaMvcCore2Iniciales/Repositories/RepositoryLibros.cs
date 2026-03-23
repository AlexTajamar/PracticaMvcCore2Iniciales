using Microsoft.EntityFrameworkCore;
using PracticaMvcCore2Iniciales.Data;
using PracticaMvcCore2Iniciales.Models;
using System.Security.Claims;

namespace PracticaMvcCore2Iniciales.Repositories
{
    public class RepositoryLibros
    {
        private LibrosContext context;
        public RepositoryLibros(LibrosContext context)
        {
            this.context = context;
        }

        public async Task<List<Libros>> GetAllLibrosAsync()
        {
            var consulta = from datos in this.context.Libros
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<List<Generos>> GetGenerosAsync()
        {
            var consulta = from datos in this.context.Generos
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Libros> FindLibroAsync(int idlibro)
        {
            return await this.context.Libros.FirstOrDefaultAsync(x => x.IdLibro == idlibro);
        }

        public async Task<Generos> FindGeneroAsync(int idgenero)
        {
            return await this.context.Generos.FirstOrDefaultAsync(x => x.IdGenero == idgenero);
        }

        public async Task<List<Libros>> GetLibrosPorGeneroAsync(int idgenero)
        {
            return await this.context.Libros.Where(l => l.IdGenero == idgenero).ToListAsync();
        }

        public async Task<List<Libros>> GetCarritoAsync(List<int> carrito)
        {
            if (carrito == null || carrito.Count == 0)
            {
                return new List<Libros>();
            }

            return await context.Libros
                .Where(c => carrito.Contains(c.IdLibro))
                .ToListAsync();
        }

        public async Task<List<Usuarios>> GetUsuariosAsync()
        {
            return await context.Usuarios.ToListAsync();
        }

        public async Task<Usuarios> FindUsuarioByIdAsync(int id)
        {
            return await context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        public async Task<int> GetUltimoIdPedido()
        {
            var ultimoId = await this.context.Pedidos.MaxAsync(p => (int?)p.IdPedido);
            return ultimoId ?? 1;
        }

        public async Task<int> GetUltimaFactura()
        {
            var ultimaFactura = await this.context.Pedidos.MaxAsync(f => (int?)f.IdFactura);
            return ultimaFactura ?? 1;
        }

        public async Task<List<VistaPedidos>> GetComprasByUsuarioAsync(int idusuario)
        {
            return await this.context.VistaPedidos.Where(c => c.IdUsuario == idusuario).ToListAsync();
        }

        public async Task ComprarProducto(Pedido pedido)
        {
            
            context.Pedidos.Add(pedido);
            await context.SaveChangesAsync();
        }

        public async Task<List<VistaPedidos>>GetPedidosCliente(int user)
        {
           
            return await context.VistaPedidos.Where(c => c.IdUsuario == user).ToListAsync();
        }
    }
}
