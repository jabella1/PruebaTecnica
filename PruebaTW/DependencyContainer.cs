using Carter;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PruebaTW.Domain.Options;
using PruebaTW.Infrastructure.Repositories.RepositoryInjection;
using System.Data;
using Microsoft.EntityFrameworkCore;
using PruebaTW.Infrastructure.Persistence;

namespace PruebaTW;

public static class DependencyContainer
{
    public static IServiceCollection AddPruebaTecnicaServices(this IServiceCollection services, IConfiguration configuration)
    {
        #region Versioning y MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
        #endregion

        #region Carter
        services.AddCarter();
        #endregion

        #region DB Connection (Dapper)
        services.AddScoped<IDbConnection>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<AppSettings>>().Value;
            return new SqlConnection(settings.ConnectionString);
        });
        #endregion
        
        #region EF Core DbContext
        services.AddDbContext<PruebaTwContext>((sp, options) =>
        {
            var settings = sp.GetRequiredService<IOptions<AppSettings>>().Value;
            options.UseSqlServer(settings.ConnectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure();
            });
        });
        #endregion

        #region Repositorios
        services.AgregarRepositorios();
        #endregion

        return services;
    }
}