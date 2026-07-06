using SIGEBI.Domain.Entities.Catalogo;

namespace SIGEBI.Persistence.Interfaces.Catalogo
{
    public interface IRecursoAutorRepository
    {
        Task AgregarAsync(RecursoAutor recursoAutor);

        Task EliminarAsync(int recursoBibliograficoId, int autorId);

        Task<List<RecursoAutor>> ObtenerPorRecursoIdAsync(int recursoBibliograficoId);
    }
}
