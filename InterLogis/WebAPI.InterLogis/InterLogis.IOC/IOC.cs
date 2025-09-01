using InterLogis.Domain.Services.OrderService;
using InterLogis.Domain.Services.ProductService;
using InterLogis.ProductService;
using Microsoft.Extensions.DependencyInjection;

namespace InterLogis.IOC
{
    public class IOC
    {
        public static void AddServices(IServiceCollection services)
        {
            services.AddScoped<IOrderService, OrderService.OrderService>();
            services.AddScoped<IOrderRepository, OrderRepository.OrderRepository>();
            services.AddScoped<IProductService, ProductService.ProductService>();
            services.AddScoped<IProductRepository, ProductRepository.ProductRepository>();
        }
    }
}
