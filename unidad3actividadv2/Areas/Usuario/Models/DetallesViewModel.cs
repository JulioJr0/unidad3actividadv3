namespace unidad3actividadv2.Areas.Usuario.Models
{
    public class DetallesViewModel
    {
        public int Id { get; set; }
        public string NombreEspecie { get; set; } = null!;
        public string NombreClase { get; set; } = null!;
        public string? Habitat { get; set; }
        public decimal? Peso { get; set; }
        public string? Tamaño { get; set; } = null!;
        public string? Observaciones { get; set; }
    }
}
