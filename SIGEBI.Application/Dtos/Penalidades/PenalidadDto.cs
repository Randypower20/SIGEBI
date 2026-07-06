using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Penalidades
{
    public class PenalidadDto
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public string? UsuarioNombre { get; set; }

        public int PrestamoId { get; set; }

        public string Motivo { get; set; } = string.Empty;

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaResolucion { get; set; }

        public string? MotivoResolucion { get; set; }

        public int? UsuarioResolucionId { get; set; }

        public EstadoPenalizacion Estado { get; set; }

    }
}
