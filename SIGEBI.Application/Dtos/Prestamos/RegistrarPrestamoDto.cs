namespace SIGEBI.Application.Dtos.Prestamos
{
    public class RegistrarPrestamoDto
    {
        public int? SolicitudPrestamoId { get; set; }

        public int UsuarioId { get; set; }

        public int EjemplarId { get; set; }

        public DateTime FechaLimite { get; set; }
    }
}
