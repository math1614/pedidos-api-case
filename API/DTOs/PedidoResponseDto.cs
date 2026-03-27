using Domain.Enums;

namespace API.DTOs;

public class PedidoResponseDto
{
    public Guid Id { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public PedidoStatus Status { get; set; }
    public decimal ValorTotal { get; set; }
    public List<ItemPedidoResponseDto> Itens { get; set; } = new();
}
