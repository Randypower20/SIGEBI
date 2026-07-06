using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces.Notificaciones;
using SIGEBI.Application.Services.Notificaciones;
using SIGEBI.Persistence.Interfaces.Notificaciones;
using SIGEBI.Persistence.Repositories.Notificaciones;

namespace SIGEBI.IOC
{
    public static class NotificacionesDependency
    {
        public static void AddNotificacionesDependency(this IServiceCollection services)
        {
            services.AddScoped<INotificacionRepository, NotificacionRepository>();






            services.AddScoped<INotificacionService, NotificacionService>();

        }
    }
}
