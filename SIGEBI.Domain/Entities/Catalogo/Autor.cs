using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Catalogo
{
    public class Autor : BaseEntity
    {
        public string Nombre { get; set; }

        public string? Apellido { get; set; }

        public string? CorreoElectronico { get; set; }

        public string? Especialidad { get; set; }
    }
}
