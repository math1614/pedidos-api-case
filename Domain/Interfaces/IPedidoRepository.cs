using Domain.Entities;
using Domain.Enums;
using Domain.Utils;

namespace Domain.Interfaces;

public interface IPedidoRepository
{
    Task AddAsync(Pedido pedido, CancellationToken ct = default);
    Task<Pedido?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Pedido>> ListAsync(PedidoStatus? status, CancellationToken ct = default);
    Task UpdateAsync(Pedido pedido, CancellationToken ct = default);
    Task<PagedResult<Pedido>> ListPagedAsync(PedidoStatus? status, int pageNumber, int pageSize, CancellationToken ct = default);

}
