namespace SIGEBI.Application.Dtos.Auditoria
{
    public class RegistroAuditoriaDto
    {
        public int Id { get; set; }

        public int? UsuarioId { get; set; }

        public string? UsuarioNombre { get; set; }

        public string Modulo { get; set; } = string.Empty;

        public string TipoAccion { get; set; } = string.Empty;

        public string Resultado { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public string? Descripcion { get; set; }
    }
}
