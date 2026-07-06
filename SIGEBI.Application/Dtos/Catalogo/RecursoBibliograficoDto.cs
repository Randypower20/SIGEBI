namespace SIGEBI.Application.Dtos.Catalogo
{
    public class RecursoBibliograficoDto
    {
        public int Id { get; set; }

        public string Identificador { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public DateTime? FechaPublicacion { get; set; }

        public int CategoriaId { get; set; }

        public string? CategoriaNombre { get; set; }

        public List<AutorDto> Autores { get; set; } = new();

        public int CantidadEjemplares { get; set; }

        public int CantidadDisponibles { get; set; }
    }
}
