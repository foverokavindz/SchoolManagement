using Finbuckle.MultiTenant;
using Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    // the purpose of this pattern is to hide infrastructure dependencies from the entry point DI container and keep your architecture clean and decoupled.
    public static class Startup
    {
        public static IServiceCollection AddMultitenancyServices(this IServiceCollection services, IConfiguration config)
        {
            return services
                .AddDbContext<TenantDbContext>(options => options.UseSqlServer(config.GetConnectionString("DefaultConnection")))
                .AddMultiTenant<SchoolTenantInfo>() // Tenant resolution strategies, Defines how a tenant is identified per request
                    .WithHeaderStrategy(TenancyConstants.TenantIdName)
                    .WithClaimStrategy(TenancyConstants.TenantIdName)
                    .WithEFCoreStore<TenantDbContext, SchoolTenantInfo>()
                    .Services;
        }
    }
}
