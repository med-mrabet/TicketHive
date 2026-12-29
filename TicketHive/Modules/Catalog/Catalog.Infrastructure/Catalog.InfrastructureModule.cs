using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Modules.Catalog.Catalog.Infrastructure;

public static class CatalaogInfrastructureModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services)
    {
        services.AddDbContext<CatalogDbContext>((sp, options) =>
            options.UseSqlServer(
                sp.GetRequiredService<IConfiguration>().GetConnectionString("Database"),
                sql => sql.MigrationsHistoryTable(HistoryRepository.DefaultTableName,
                        CatalogDbContext.Schema)));
        // Repositories, handlers and validators are added in Phases 2-3
        return services;
    }

    //public static IEndpointRouteBuilder MapCatalogModule(this IEndpointRouteBuilder app)
    //{
    //    // Endpoints are added in Phase 3
    //    return app;

    //}
}
