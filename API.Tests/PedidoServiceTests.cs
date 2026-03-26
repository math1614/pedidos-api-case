using API.Tests.Fakes;
using Domain.Entities;
using Domain.Enums;
using Domain.Services;
using Xunit;

public class PedidoServiceTests
{
    [Fact]
    public async Task Criar_Deve_Calcular_ValorTotal()
    {
        var repo = new FakePedidoRepository();
        var service = new PedidoService(repo);

        var pedido = new Pedido
        {
            ClienteNome = "Matheus",
            Itens = new List<ItemPedido>
            {
                new() { ProdutoNome = "Produto A", Quantidade = 2, PrecoUnitario = 100m },
                new() { ProdutoNome = "Produto B", Quantidade = 1, PrecoUnitario = 50m }
            }
        };

        var criado = await service.CriarAsync(pedido);

        Assert.Equal(250m, criado.ValorTotal);
        Assert.Equal(PedidoStatus.Novo, criado.Status);
    }

    [Fact]
    public async Task Criar_Nao_Deve_Permitir_Pedido_Sem_Itens()
    {
        var repo = new FakePedidoRepository();
        var service = new PedidoService(repo);

        var pedido = new Pedido
        {
            ClienteNome = "Teste",
            Itens = new List<ItemPedido>()
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CriarAsync(pedido));
    }

    [Fact]
    public async Task Pagar_Deve_Alterar_Status_Para_Pago()
    {
        var repo = new FakePedidoRepository();
        var service = new PedidoService(repo);

        var pedido = new Pedido
        {
            ClienteNome = "Cliente",
            Itens = new List<ItemPedido>
            {
                new() { ProdutoNome = "Produto", Quantidade = 1, PrecoUnitario = 100m }
            }
        };

        var criado = await service.CriarAsync(pedido);

        await service.PagarAsync(criado.Id);

        Assert.Equal(PedidoStatus.Pago, criado.Status);
    }

    [Fact]
    public async Task Cancelar_Nao_Deve_Permitir_Quando_Pedido_Esta_Pago()
    {
        var repo = new FakePedidoRepository();
        var service = new PedidoService(repo);

        var pedido = new Pedido
        {
            ClienteNome = "Cliente",
            Itens = new List<ItemPedido>
            {
                new() { ProdutoNome = "Produto", Quantidade = 1, PrecoUnitario = 100m }
            }
        };

        var criado = await service.CriarAsync(pedido);
        await service.PagarAsync(criado.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CancelarAsync(criado.Id));
    }
}
