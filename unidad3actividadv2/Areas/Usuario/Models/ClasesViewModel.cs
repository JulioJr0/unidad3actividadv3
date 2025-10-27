namespace unidad3actividadv2.Areas.Usuario.Models
{
    public class ClasesViewModel
    {
        public string NombreClase { get; set; } = null!;
        public IEnumerable<EspeciesModel> Especies { get; set; } = null!;
    }
    public class EspeciesModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }
}
