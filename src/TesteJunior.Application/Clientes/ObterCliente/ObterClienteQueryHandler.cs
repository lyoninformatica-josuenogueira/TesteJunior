using TesteJunior.Application.Messaging;
using TesteJunior.Domain.Clientes;
using TesteJunior.Domain.Shared;

namespace TesteJunior.Application.Clientes.ObterCliente;

public sealed class ObterClienteQueryHandler : IQueryHandler<ObterClienteQuery, ClienteResponse>
{
    private readonly IClienteRepository _clienteRepository;

    public ObterClienteQueryHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<ClienteResponse>> Handle(
        ObterClienteQuery request,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.Id, cancellationToken);

        if (cliente is null)
        {
            return Result.Failure<ClienteResponse>(
                Error.Create("Cliente.NaoEncontrado", "Cliente não encontrado."));
        }

        return new ClienteResponse(cliente.Id, cliente.Nome, cliente.Cpf);
    }
}
