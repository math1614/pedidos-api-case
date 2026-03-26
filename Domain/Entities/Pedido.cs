
using Domain.Enums;

namespace Domain.Entities
{
    public class Pedido
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ClienteNome { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public PedidoStatus Status { get; set; } = PedidoStatus.Novo;

        public decimal ValorTotal { get; private set; }
        public List<ItemPedido> Itens { get; set; } = new();

        public void RecalcularTotal()
            => ValorTotal = Itens.Sum(i => i.Quantidade * i.PrecoUnitario);

        public void Cancelar()
        {
            if (Status == PedidoStatus.Pago)
                throw new InvalidOperationException("Pedido Pago não pode ser cancelado.");

            Status = PedidoStatus.Cancelado;
        }
        public void Pagar()
        {
            if (Status != PedidoStatus.Novo)
                throw new InvalidOperationException("Apenas pedidos com status Novo podem ser pagos.");

            Status = PedidoStatus.Pago;
        }


    }
}
