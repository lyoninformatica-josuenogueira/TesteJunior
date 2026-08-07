using MediatR;
using TesteJunior.Application.Clientes.CriarCliente;
using TesteJunior.Application.Clientes.ObterCliente;

namespace TesteJunior.API.Endpoints;

public static class ClienteEndpoints
{
    public static IEndpointRouteBuilder MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/clientes")
            .WithTags("Clientes");

        group.MapPost("/", async (CriarClienteCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("CriarCliente")
        .WithDescription("Cadastra um novo cliente.");

        group.MapGet("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new ObterClienteQuery(id), cancellationToken);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(result.Error);
        })
        .WithName("ObterCliente")
        .WithDescription("Obtém um cliente pelo Id.");

        return app;
    }
}
