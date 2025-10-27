using unidad3actividadv2.Areas.Usuario.Models;
using unidad3actividadv2.Models.Entities;
using unidad3actividadv2.Repositories;

namespace unidad3actividadv2.Services
{
    //PATRÓN de Inversión de Dependencia (DI)
    public class ClaseService
    {
        public ClaseService(Repository<Clase> claseService)
        {
            ClaseRepository = claseService;
        }
        public Repository<Clase> ClaseRepository { get; }

        public IEnumerable<string> GetNombreClases()
        {
            return ClaseRepository.GetAll().Select(x => x.Nombre ?? "").OrderBy(x => x);
        }

        public IndexViewModel GetListaCompletaClases()
        {
            IndexViewModel vm = new();
            vm.Clases = ClaseRepository.GetAll().OrderBy(x => x.Nombre).Select(y => new ClaseModel
            {
                Id = y.Id,
                Nombre = y.Nombre ?? "",
                Descripcion = y.Descripcion ?? ""
            });
            return vm;
        }
    }
}
