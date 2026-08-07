using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TesteJunior.Domain.Clientes;
using TesteJunior.Domain.Pedidos;
using TesteJunior.Infrastructure.Clientes;
using TesteJunior.Infrastructure.Data;
using TesteJunior.Infrastructure.Pedidos;

namespace TesteJunior.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("TesteJuniorDb"));

        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();

        return services;
    }
}
