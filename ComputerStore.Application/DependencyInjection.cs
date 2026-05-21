using ComputerStore.Application.Mappings;
using ComputerStore.Application.Services.Implementations;
using ComputerStore.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Give the compiler exactly the Action block it is asking for!
        services.AddAutoMapper(cfg => 
        {
            cfg.AddProfile<MappingProfile>();
        });

        // Register Services
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
