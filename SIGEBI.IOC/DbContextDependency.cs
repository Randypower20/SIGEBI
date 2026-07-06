using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Persistence.Context;

namespace SIGEBI.IOC
{
    public static class DbContextDependency
    {
        public static void AddDbContextDependency(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<SIGEBIContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SIGEBIContext")));
        }
    }
}
