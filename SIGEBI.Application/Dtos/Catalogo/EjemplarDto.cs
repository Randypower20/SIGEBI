using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Catalogo
{
    public class EjemplarDto
    {
        public int Id { get; set; }

        public int RecursoBibliograficoId { get; set; }

        public string? TituloRecurso { get; set; }

        public EstadoEjemplar Estado { get; set; }
    }
}
