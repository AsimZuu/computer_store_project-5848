using ComputerStore.Application.Interfaces;
using ComputerStore.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Register repositories ONLY
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}
