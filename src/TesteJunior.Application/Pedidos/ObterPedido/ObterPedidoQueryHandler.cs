using TesteJunior.Application.Messaging;
using TesteJunior.Domain.Pedidos;
using TesteJunior.Domain.Shared;

namespace TesteJunior.Application.Pedidos.ObterPedido;

public sealed class ObterPedidoQueryHandler : IQueryHandler<ObterPedidoQuery, PedidoResponse>
{
    private readonly IPedidoRepository _pedidoRepository;

    public ObterPedidoQueryHandler(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<Result<PedidoResponse>> Handle(
        ObterPedidoQuery request,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.ObterPorIdAsync(request.Id, cancellationToken);

        if (pedido is null)
        {
            return Result.Failure<PedidoResponse>(
                Error.Create("Pedido.NaoEncontrado", "Pedido não encontrado."));
        }

        return new PedidoResponse(pedido.Id, pedido.CodigoRastreio, pedido.DescricaoItem, pedido.ClienteId);
    }
}
