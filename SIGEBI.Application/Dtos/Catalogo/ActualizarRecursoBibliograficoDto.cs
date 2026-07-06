namespace SIGEBI.Application.Dtos.Catalogo
{
    public class ActualizarRecursoBibliograficoDto
    {
        public int Id { get; set; }

        public string Identificador { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public DateTime? FechaPublicacion { get; set; }

        public int CategoriaId { get; set; }

        public List<int> AutoresIds { get; set; } = new();
    }
}
