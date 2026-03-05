using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Infrastructure.Repositories.RepositoryInjection;

public static class RegistrarRepositorios
{
    public static IServiceCollection AgregarRepositorios(this IServiceCollection services)
    {
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IOrdenRepository, OrdenRepository>();
        return services;
    }
}