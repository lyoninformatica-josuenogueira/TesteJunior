using Microsoft.EntityFrameworkCore;
using TesteJunior.Domain.Clientes;
using TesteJunior.Infrastructure.Data;

namespace TesteJunior.Infrastructure.Clientes;

public class ClienteRepository : IClienteRepository
{
    private readonly ApplicationDbContext _context;

    public ClienteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        Cliente cliente,
        CancellationToken cancellationToken = default)
    {
        await _context.Clientes.AddAsync(cliente, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Cliente?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Clientes
            .AsNoTracking()
            .SingleOrDefaultAsync(cliente => cliente.Id == id, cancellationToken);
    }
}
