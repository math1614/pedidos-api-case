using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Utils;

namespace API.Tests.Fakes;

public class FakePedidoRepository : IPedidoRepository
{
    private readonly List<Pedido> _pedidos = new();

    public Task AddAsync(Pedido pedido, CancellationToken ct = default)
    {
        _pedidos.Add(pedido);
        return Task.CompletedTask;
    }

    public Task<Pedido?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var pedido = _pedidos.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(pedido);
    }

    public Task<List<Pedido>> ListAsync(PedidoStatus? status, CancellationToken ct = default)
    {
        var lista = status.HasValue
            ? _pedidos.Where(p => p.Status == status.Value).ToList()
            : _pedidos.ToList();

        return Task.FromResult(lista);
    }

    public Task UpdateAsync(Pedido pedido, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<PagedResult<Pedido>> ListPagedAsync(PedidoStatus? status,int pageNumber,int pageSize,CancellationToken ct = default)
    {
        var query = status.HasValue
            ? _pedidos.Where(p => p.Status == status.Value)
            : _pedidos.AsEnumerable();

        var totalCount = query.Count();

        var items = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var result = new PagedResult<Pedido>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return Task.FromResult(result);
    }

}
