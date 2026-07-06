using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Catalogo
{
    public class RecursoBibliografico : BaseEntity
    {
        public string Identificador { get; set; }

        public string Titulo { get; set; }

        public DateTime? FechaPublicacion { get; set; }

        public int CategoriaId { get; set; }
    }
}
