using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces.Auditoria;
using SIGEBI.Application.Services.Auditoria;
using SIGEBI.Persistence.Interfaces.Auditoria;
using SIGEBI.Persistence.Repositories.Auditoria;

namespace SIGEBI.IOC
{
    public static class AuditoriaDependency
    {
        public static void AddAuditoriaDependency(this IServiceCollection services)
        {
            services.AddScoped<IRegistroAuditoriaRepository, RegistroAuditoriaRepository>();



            services.AddScoped<IRegistroAuditoriaService, RegistroAuditoriaService>();

        }
    }
}
