using TesteJunior.Application.Messaging;
using TesteJunior.Domain.Clientes;
using TesteJunior.Domain.Pedidos;
using TesteJunior.Domain.Shared;

namespace TesteJunior.Application.Pedidos.CriarPedido;

public class CriarPedidoCommandHandler : ICommandHandler<CriarPedidoCommand, Guid>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IClienteRepository _clienteRepository;

    public CriarPedidoCommandHandler(IPedidoRepository pedidoRepository, IClienteRepository clienteRepository)
    {
        _pedidoRepository = pedidoRepository;
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<Guid>> Handle(CriarPedidoCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(
            request.ClienteId,
            cancellationToken);

        if (cliente != null)
        {
            var pedido = new Pedido
            {
                Id = Guid.NewGuid(),
                CodigoRastreio = "PED-" + new Random().Next(100000, 999999),
                DescricaoItem = request.DescricaoItem,
                ClienteId = request.ClienteId
            };

            await _pedidoRepository.AdicionarAsync(pedido, cancellationToken);

            return pedido.Id;
        }
        else
        {
            return Result.Failure<Guid>(Error.Create("Cliente.NaoEncontrado", "Não foi possível criar o pedido porque o cliente não existe."));
        }
    }
}
