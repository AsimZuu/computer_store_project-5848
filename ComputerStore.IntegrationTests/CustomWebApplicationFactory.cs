using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace ComputerStore.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Nuke the real database repository from the dependency injection container
            services.RemoveAll(typeof(IProductRepository));

            // Create a fake repository pre-loaded with our exact test data
            var mockRepo = new Mock<IProductRepository>();

            var cpuCat = new Category { Id = 1, Name = "CPU", Description = "Processors" };
            var keyCat = new Category { Id = 2, Name = "Keyboard", Description = "Typing" };

            var cpu = new Product { Id = 1, Name = "Intel Core i9", Price = 475.99, Quantity = 5, Categories = new List<Category> { cpuCat } };
            var keyboard = new Product { Id = 2, Name = "Razer Keyboard", Price = 89.99, Quantity = 5, Categories = new List<Category> { keyCat } };

            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cpu);
            mockRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(keyboard);

            // Inject the fake repository back into the API
            services.AddScoped<IProductRepository>(_ => mockRepo.Object);
        });
    }
}
