using Microsoft.AspNetCore.Mvc;
using unidad3actividadv2.Services;

namespace unidad3actividadv2.Areas.Usuario.Controllers
{
    [Area("Usuario")]
    public class HomeController : Controller
    {
        private readonly ClaseService claseService;
        private readonly EspeciesService especiesService;

        public HomeController(ClaseService claseService, EspeciesService especiesService)
        {
            this.claseService = claseService;
            this.especiesService = especiesService;
        }
        public IActionResult Index()
        {
            var vm = claseService.GetListaCompletaClases();
            return View(vm);
        }
        public IActionResult Clases(string? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            var vm = especiesService.GetEspeciesByClase(id!);

            return View(vm);
        }
        public IActionResult Detalles(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            var vm = especiesService.GetEspecie(id.Value);
            return View(vm);
        }
    }
}
