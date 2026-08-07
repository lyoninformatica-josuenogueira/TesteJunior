using TesteJunior.Application.Messaging;

namespace TesteJunior.Application.Clientes.ObterCliente;

public record ObterClienteQuery(Guid Id) : IQuery<ClienteResponse>;

public record ClienteResponse(Guid Id, string Nome, string Cpf);
