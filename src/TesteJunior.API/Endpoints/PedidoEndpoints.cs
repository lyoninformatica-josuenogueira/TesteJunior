using MediatR;
using TesteJunior.Application.Pedidos.CriarPedido;
using TesteJunior.Application.Pedidos.ObterPedido;

namespace TesteJunior.API.Endpoints;

public static class PedidoEndpoints
{
    public static IEndpointRouteBuilder MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/pedidos")
            .WithTags("Pedidos");

        group.MapPost("/", async (CriarPedidoCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("CriarPedido")
        .WithDescription("Cadastra um novo pedido.");

        group.MapGet("/{idPedido:guid}", async (
            Guid idPedido,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new ObterPedidoQuery(idPedido), cancellationToken);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(result.Error);
        })
        .WithName("ObterPedido")
        .WithDescription("Obtém um pedido pelo IdPedido.");

        return app;
    }
}
