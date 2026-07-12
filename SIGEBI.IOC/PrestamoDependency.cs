using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces.Prestamos;
using SIGEBI.Application.Services.Prestamos;
using SIGEBI.Persistence.Interfaces.Prestamos;
using SIGEBI.Persistence.Repositories.Prestamos;

namespace SIGEBI.IOC
{
    public static class PrestamoDependency
    {
        public static void AddPrestamoDependency(this IServiceCollection services)
        {
            //Repositorios
            services.AddScoped<IPrestamoRepository, PrestamoRepository>();
            services.AddScoped<ISolicitudPrestamoRepository, SolicitudPrestamoRepository>();





            //Servicios
            services.AddScoped<IPrestamoService, PrestamoService>();
            services.AddScoped<ISolicitudPrestamoService, SolicitudPrestamoService>();
            services.AddScoped<IDevolucionService, DevolucionService>();
        }
    }
}
