using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SIGEBI.IOC
{
    public static class DependencyInjection
    {
        public static void AddSIGEBIDependency(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContextDependency(configuration);

            services.AddUsuariosDependency();
            services.AddCatalogoDependency();
            services.AddPrestamoDependency();
            services.AddPenalidadesDependency();
            services.AddNotificacionesDependency();
            services.AddAuditoriaDependency();
        }

    }
}
