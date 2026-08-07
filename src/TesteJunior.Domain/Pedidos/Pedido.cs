namespace TesteJunior.Domain.Pedidos;

public class Pedido
{
    public Guid Id { get; set; }
    public string CodigoRastreio { get; set; }
    public string DescricaoItem { get; set; }
    public Guid ClienteId { get; set; }
}
