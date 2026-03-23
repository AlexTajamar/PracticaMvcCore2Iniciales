using PracticaMvcCore2Iniciales.Models;
using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2Iniciales.Repositories;

namespace PreparacionExamenMvc2.ViewComponents
{
    public class MenuCategoriasViewComponent: ViewComponent
    {
        private RepositoryLibros repo;

        public MenuCategoriasViewComponent(RepositoryLibros repo)
        {
            this.repo = repo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Generos> generos = await this.repo.GetGenerosAsync();
            return View(generos);
        }
    }
}
