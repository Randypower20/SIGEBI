using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces.Usuarios;
using SIGEBI.Application.Services.Usuarios;
using SIGEBI.Persistence.Interfaces.Usuarios;
using SIGEBI.Persistence.Repositories.Usuarios;

namespace SIGEBI.IOC
{
    public static class UsuariosDependency
    {
        public static void AddUsuariosDependency(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ITipoUsuarioRepository, TipoUsuarioRepository>();









            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ITipoUsuarioService, TipoUsuarioService>();
        }
    }
}
