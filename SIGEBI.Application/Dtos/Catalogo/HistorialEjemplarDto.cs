using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Catalogo
{
    public class HistorialEjemplarDto
    {
        public int Id { get; set; }

        public int EjemplarId { get; set; }

        public EstadoEjemplar EstadoAnterior { get; set; }

        public EstadoEjemplar EstadoNuevo { get; set; }

        public DateTime FechaHora { get; set; }

        public int? UsuarioId { get; set; }

        public string? UsuarioNombre { get; set; }
    }
}
