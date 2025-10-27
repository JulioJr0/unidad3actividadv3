using System.ComponentModel.DataAnnotations;
using unidad3actividadv2.Areas.Usuario.Models;

namespace unidad3actividadv2.Areas.Admin.Models
{
    public class IndexAdminEspeciesViewModel
    {
        public IEnumerable<EspecieModel> EspeciesAdmin { get; set; } = null!;
    }
        public class EspecieModel
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = null!;
            public string Clase { get; set; } = null!;
        }
    public class AgregarAdminEspeciesViewModel
    {
        [Required]
        [MaxLength(45, ErrorMessage = "El nombre de la especie no puede tener más de 45 carácteres")]
        public string Nombre { get; set; } = null!;
        public IEnumerable<ClaseAdminModel>? ClaseAdmin { get; set; }
        [Required]
        public int IdClase { get; set; }
        [MaxLength(45, ErrorMessage = "El nombre de la especie no puede tener más de 45 carácteres")]
        public string? Habitat { get; set; } = null!;
        public decimal? Peso { get; set; }
        public int? Tamaño { get; set; } = null!;
        public IFormFile? Imagen { get; set; } //cualquier archivo pdf mp3 excel etc
        [MaxLength(100, ErrorMessage = "Las observaciones no pueden tener más de 100 carácteres")]
        public string? Observaciones { get; set; } = null!;
    }
        public class ClaseAdminModel
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = null!;
        }
    public class EditarAdminEspeciesViewModel : AgregarAdminEspeciesViewModel
    {
        public int Id { get; set; }
    }
    public class EliminarAdminEspeciesViewModel : EspecieModel
    {
    }
}
//repositorios
// // viewmodels
//servicios
//vistas
//controladores