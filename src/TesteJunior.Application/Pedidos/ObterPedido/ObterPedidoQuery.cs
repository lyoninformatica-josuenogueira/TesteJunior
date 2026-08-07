using TesteJunior.Application.Messaging;

namespace TesteJunior.Application.Pedidos.ObterPedido;

public record ObterPedidoQuery(Guid Id) : IQuery<PedidoResponse>;

public record PedidoResponse(Guid Id, string CodigoRastreio, string DescricaoItem, Guid ClienteId);
