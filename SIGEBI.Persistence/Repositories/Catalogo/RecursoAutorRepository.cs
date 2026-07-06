using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Persistence.Repositories.Catalogo
{
    public class RecursoAutorRepository : IRecursoAutorRepository
    {
        private readonly SIGEBIContext _context;

        public RecursoAutorRepository(SIGEBIContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(RecursoAutor recursoAutor)
        {
            await _context.RecursosAutores.AddAsync(recursoAutor);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int recursoBibliograficoId, int autorId)
        {
            var recursoAutor = await _context.RecursosAutores
                .FirstOrDefaultAsync(x =>
                    x.RecursoBibliograficoId == recursoBibliograficoId &&
                    x.AutorId == autorId);

            if (recursoAutor is not null)
            {
                _context.RecursosAutores.Remove(recursoAutor);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<RecursoAutor>> ObtenerPorRecursoIdAsync(int recursoBibliograficoId)
        {
            return await _context.RecursosAutores
                .Where(x => x.RecursoBibliograficoId == recursoBibliograficoId)
                .ToListAsync();
        }
    }
}
