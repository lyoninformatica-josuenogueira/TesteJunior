using TesteJunior.Application.Messaging;

namespace TesteJunior.Application.Pedidos.CriarPedido;

public record CriarPedidoCommand(string DescricaoItem, Guid ClienteId) : ICommand<Guid>;
