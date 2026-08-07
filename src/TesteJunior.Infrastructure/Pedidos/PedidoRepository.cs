using Microsoft.EntityFrameworkCore;
using TesteJunior.Domain.Pedidos;
using TesteJunior.Infrastructure.Data;

namespace TesteJunior.Infrastructure.Pedidos;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        Pedido pedido,
        CancellationToken cancellationToken = default)
    {
        await _context.Pedidos.AddAsync(pedido, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Pedido?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .SingleOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);
    }
}
