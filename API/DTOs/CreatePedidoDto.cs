namespace API.DTOs;

public class CreatePedidoDto
{
    public string ClienteNome { get; set; } = string.Empty;
    public List<CreateItemPedidoDto> Itens { get; set; } = new();
}