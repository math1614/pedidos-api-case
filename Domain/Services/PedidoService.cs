using Domain.Entities;
using Domain.Interfaces;
using Domain.Utils;
using Domain.Enums;

namespace Domain.Services;

public class PedidoService
{
    private readonly IPedidoRepository _repo;

    public PedidoService(IPedidoRepository repo)
    {
        _repo = repo;
    }

    public async Task<Pedido> CriarAsync(Pedido pedido, CancellationToken ct = default)
    {
        if (pedido.Itens is null || pedido.Itens.Count == 0)
            throw new ArgumentException("Não permitir pedido sem itens.");

        if (pedido.Itens.Any(i => i.Quantidade <= 0))
            throw new ArgumentException("Quantidade deve ser > 0.");

        pedido.RecalcularTotal();

        await _repo.AddAsync(pedido, ct);
        return pedido;
    }
    
    public Task<PagedResult<Pedido>> ListarPaginadoAsync(PedidoStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
        => _repo.ListPagedAsync(status, pageNumber, pageSize, ct);

    public Task<Pedido?> ObterAsync(Guid id, CancellationToken ct = default)
        => _repo.GetByIdAsync(id, ct);

    public Task<List<Pedido>> ListarAsync(Domain.Enums.PedidoStatus? status, CancellationToken ct = default)
        => _repo.ListAsync(status, ct);

    public async Task CancelarAsync(Guid id, CancellationToken ct = default)
    {
        var pedido = await _repo.GetByIdAsync(id, ct);
        if (pedido is null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        pedido.Cancelar();
        await _repo.UpdateAsync(pedido, ct);
    }

    public async Task PagarAsync(Guid id, CancellationToken ct = default)
    {
        var pedido = await _repo.GetByIdAsync(id, ct);

        if (pedido is null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        pedido.Pagar();
        await _repo.UpdateAsync(pedido, ct);
    }
    
}
