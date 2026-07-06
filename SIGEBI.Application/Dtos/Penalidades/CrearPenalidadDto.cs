namespace SIGEBI.Application.Dtos.Penalidades
{
    public class CrearPenalidadDto
    {
        public int UsuarioId { get; set; }

        public int PrestamoId { get; set; }

        public string Motivo { get; set; } = string.Empty;
    }
}
