using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces.Penalidades;
using SIGEBI.Application.Services.Penalidades;
using SIGEBI.Persistence.Interfaces.Penalidades;
using SIGEBI.Persistence.Repositories.Penalidades;

namespace SIGEBI.IOC
{
    public static class PenalidadesDependency
    {
        public static void AddPenalidadesDependency(this IServiceCollection services)
        {
            services.AddScoped<IPenalidadRepository, PenalidadRepository>();








            services.AddScoped<IPenalidadService, PenalidadService>();

        }
    }
}
