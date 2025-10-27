using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using unidad3actividadv2.Areas.Admin.Models;
using unidad3actividadv2.Areas.Usuario.Models;
using unidad3actividadv2.Models.Entities;
using unidad3actividadv2.Repositories;

namespace unidad3actividadv2.Services
{
    //PATRÓN de Inversión de Dependencia (DI)
    public class EspeciesService //aquí va todo el codigo prácticamente, el servicio hace todo el trabajo
    {
        public EspeciesService(Repository<Especies> especiesRepository, Repository<Clase> claseRepository, IWebHostEnvironment hostEnvironment)
        {
            EspeciesRepository = especiesRepository;
            ClaseRepository = claseRepository;
            HostEnvironment = hostEnvironment;
        }

        public Repository<Especies> EspeciesRepository { get; }
        public Repository<Clase> ClaseRepository { get; }
        public IWebHostEnvironment HostEnvironment { get; }

        public ClasesViewModel GetEspeciesByClase(string nombreClase)
        {
            ClasesViewModel vm = new();
            vm.NombreClase = nombreClase;
            vm.Especies = EspeciesRepository.GetAll()
                .AsQueryable() // <-- cuando no tengo esto no me funciona.
                .Where(x => x.IdClaseNavigation != null && x.IdClaseNavigation.Nombre == nombreClase)
                //.Where(x => x.IdClaseNavigation != null && x.IdClaseNavigation.Nombre == nombreClase)
                .OrderBy(x => x.Especie)
                .Select(x => new EspeciesModel
                {
                    Id = x.Id,
                    Nombre = x.Especie
                });
            return vm;
        }

        public DetallesViewModel? GetEspecie(int idEspecie)
        {
            DetallesViewModel? vm = EspeciesRepository.GetAll()
                .AsQueryable().Include(x => x.IdClaseNavigation)
                .Where(x => x.Id == idEspecie).Select(x => new DetallesViewModel
                {
                    Id = x.Id,
                    NombreEspecie = x.Especie,
                    NombreClase = x.IdClaseNavigation.Nombre ?? "",
                    Habitat = x.Habitat,
                    Peso = (decimal?)x.Peso,
                    Tamaño = x.Tamaño.ToString() ?? "",
                    Observaciones = x.Observaciones
                }).FirstOrDefault();

            return vm;
        }
        //Admin
        public IndexAdminEspeciesViewModel GetAllEspecies()//muestra el viewmodel en la vista
        {
            IndexAdminEspeciesViewModel vm = new();
            vm.EspeciesAdmin = EspeciesRepository.GetAll()
                .AsQueryable().Include(x => x.IdClaseNavigation)
                .OrderBy(x => x.Especie)
                .Select(x => new EspecieModel
                {
                    Id = x.Id,
                    Nombre = x.Especie,
                    Clase = x.IdClaseNavigation.Nombre ?? ""
                });
            return vm;
        }
        //Agregar get
        public AgregarAdminEspeciesViewModel GetforAgregar()
        {
            return new AgregarAdminEspeciesViewModel
            {
                ClaseAdmin = ClaseRepository.GetAll()
                .Select(x => new ClaseAdminModel
                {
                    Id = x.Id,
                    Nombre = x.Nombre ?? "--Sin Nombre--"
                })
            };
        }

        //Agregar post
        public void AgregarEspecie(AgregarAdminEspeciesViewModel vm)//manda el viewmodel a la Bd
        {
            var especie = new Especies
            {
                Id = 0,
                IdClase = vm.IdClase,
                Especie = vm.Nombre,
                Habitat = vm.Habitat,
                Peso = (double?)vm.Peso,
                Observaciones = vm.Observaciones,
                Tamaño = vm.Tamaño ?? 0
                //en la entidad no hay imagen
            };//EF cunado agrego algo, el id va como 0.
            EspeciesRepository.Insert(especie); // quien valida es el controlador //antes de estto no sé el id autoincrementable

            var id = especie.Id; //el valor del autoincrementable. EF lo trajo. 
            if (vm.Imagen != null)
            {
                AgregarImagen(vm.Imagen, id);
            }
        }
        public void AgregarImagen(IFormFile archivo, int idEspecie)
        {
            if (archivo.Length > (1024 * 1024) * 2)//2mb//length, headers, content
            {
                throw new ArgumentException("Seleccione una imagen de 2MB o menos");
            }
            if (archivo.ContentType != "image/jpeg")//MINE TYPE no usar extención para verificar
            {
                throw new ArgumentException("Seleccione una imagen JPEG o JPG");
            }

            var ruta = HostEnvironment.WebRootPath + $"/especies/{idEspecie}.jpg";
            Directory.CreateDirectory("wwwroot/especies/");
            var file = File.Create(ruta);
            archivo.CopyTo(file);
            file.Close();
        }
        //Editar get
        public EditarAdminEspeciesViewModel GetForEditar(int id)
        {
            var entidad = EspeciesRepository.Get(id);
            if (entidad == null)
            {
                throw new ArgumentException("Especie no encontrada");
            }
            return new EditarAdminEspeciesViewModel
            {
                Id = entidad.Id,
                Nombre = entidad.Especie,
                IdClase = (int)entidad.IdClase,
                Habitat = entidad.Habitat,
                Peso = (decimal?)entidad.Peso,
                Tamaño = entidad.Tamaño,
                Observaciones = entidad.Observaciones,
                ClaseAdmin = ClaseRepository.GetAll()
                .Select(x => new ClaseAdminModel
                {
                    Id = x.Id,
                    Nombre = x.Nombre ?? ""
                })
            };
        }
        //Editar post 
        public void Editar(EditarAdminEspeciesViewModel vm)
        {
            var entidad = EspeciesRepository.Get(vm.Id);
            if (entidad == null) { throw new ArgumentException("Especie no encontrada"); }

            entidad.Especie = vm.Nombre;
            entidad.Observaciones = vm.Observaciones;
            entidad.Habitat  = vm.Habitat;
            entidad.Tamaño = vm.Tamaño;
            entidad.IdClase = vm.IdClase;
            entidad.Peso = (double?)vm.Peso;

            EspeciesRepository.Update(entidad);

            if(vm.Imagen != null)
            {
                AgregarImagen(vm.Imagen, entidad.Id);
            }
        }

        //Eliminar get
        public EliminarAdminEspeciesViewModel GetForEliminar(int id)
        {
            var entidad = EspeciesRepository.Get(id);
            if (entidad == null) { throw new ArgumentException("Especie no encontrada"); }

            return new EliminarAdminEspeciesViewModel
            {
                Id = entidad.Id,
                Nombre = entidad.Especie,
                Clase = ClaseRepository.Get(entidad.IdClase).Nombre
                
            };
        }

        //Eliminar post
        public void Eliminar(int id)
        {
            var entidad = EspeciesRepository.Get(id);
            if (entidad == null) { throw new ArgumentException("Especie no encontrada"); }

            EspeciesRepository.Delete(entidad.Id);
            var rutaImagen = Path.Combine(HostEnvironment.WebRootPath, "especies", $"{id}.jpg");
            if (File.Exists(rutaImagen))
            {
                File.Delete(rutaImagen);
            }
        }


    }
}
