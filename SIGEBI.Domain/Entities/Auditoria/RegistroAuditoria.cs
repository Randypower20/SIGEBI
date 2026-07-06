using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Auditoria
{
    public class RegistroAuditoria : BaseEntity
    {
        public int? UsuarioId { get; set; }

        public string Modulo { get; set; }

        public string TipoAccion { get; set; }

        public string Resultado { get; set; }

        public DateTime Fecha { get; set; }

        public string? Descripcion { get; set; }
    }
}
