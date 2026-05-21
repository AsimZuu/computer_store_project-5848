using System.Reflection;
using ComputerStore.Application.Services.Implementations;
using ComputerStore.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Register Services
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
