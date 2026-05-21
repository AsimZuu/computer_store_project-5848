using ComputerStore.Application.Mappings;
using ComputerStore.Application.Services.Implementations;
using ComputerStore.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => 
        {
            cfg.AddProfile<MappingProfile>();
        });

        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IBasketService, BasketService>(); // Added Basket

        services.AddScoped<IStockImportService, StockImportService>();
        return services;
    }
}
