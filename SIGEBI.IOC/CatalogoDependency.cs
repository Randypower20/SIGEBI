using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces.Catalogo;
using SIGEBI.Application.Services.Catalogo;
using SIGEBI.Persistence.Interfaces.Catalogo;
using SIGEBI.Persistence.Repositories.Catalogo;

namespace SIGEBI.IOC
{
    public static class CatalogoDependency
    {
        public static void AddCatalogoDependency(this IServiceCollection services)
        {
            services.AddScoped<IAutorRepository, AutorRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IRecursoBibliograficoRepository, RecursoBibliograficoRepository>();
            services.AddScoped<IEjemplarRepository, EjemplarRepository>();
            services.AddScoped<IHistorialEjemplarRepository, HistorialEjemplarRepository>();
            services.AddScoped<IRecursoAutorRepository, RecursoAutorRepository>();





            
            services.AddScoped<IAutorService, AutorService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IRecursoBibliograficoService, RecursoBibliograficoService>();
            services.AddScoped<IEjemplarService, EjemplarService>();
            services.AddScoped<IHistorialEjemplarService, HistorialEjemplarService>();
        }
    }
}
