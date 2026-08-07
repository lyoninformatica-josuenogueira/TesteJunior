using TesteJunior.Application.Messaging;
using TesteJunior.Domain.Clientes;
using TesteJunior.Domain.Shared;

namespace TesteJunior.Application.Clientes.CriarCliente;

public class CriarClienteCommandHandler : ICommandHandler<CriarClienteCommand, Guid>
{
    private readonly IClienteRepository _clienteRepository;

    public CriarClienteCommandHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<Guid>> Handle(CriarClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Cpf = request.Cpf
        };

        await _clienteRepository.AdicionarAsync(cliente, cancellationToken);

        return cliente.Id;
    }
}
