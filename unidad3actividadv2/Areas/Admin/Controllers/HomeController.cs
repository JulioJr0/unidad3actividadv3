using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using unidad3actividadv2.Areas.Admin.Models;
using unidad3actividadv2.Services;

namespace unidad3actividadv2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public HomeController(EspeciesService especiesService, ClaseService claseService)
        {
            EspeciesService = especiesService;
            ClaseService = claseService;
        }
        public EspeciesService EspeciesService { get; set; }
        public ClaseService ClaseService { get; set; }

        public IActionResult Index()
        {
            var vm = EspeciesService.GetAllEspecies();
            return View(vm);
        }
        [HttpGet]
        public IActionResult Agregar()
        {
            var vm = EspeciesService.GetforAgregar();
            return View(vm);
        }
        [HttpPost]
        public IActionResult Agregar(AgregarAdminEspeciesViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ClaseAdmin = EspeciesService.GetforAgregar().ClaseAdmin;
                return View(vm);
            }
            EspeciesService.AgregarEspecie(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var vm = EspeciesService.GetForEditar(id);
            return View(vm);
            
        }
        [HttpPost]
        public IActionResult Editar(EditarAdminEspeciesViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ClaseAdmin = EspeciesService.GetforAgregar().ClaseAdmin;
                return View(vm);
            }
            EspeciesService.Editar(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var vm = EspeciesService.GetForEliminar(id);
            return View(vm);
        }
        [HttpPost]
        public IActionResult Eliminar(EliminarAdminEspeciesViewModel vm)
        {
            EspeciesService.Eliminar(vm.Id);
            return RedirectToAction("Index");
        }
    }
}
