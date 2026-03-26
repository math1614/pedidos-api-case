using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Domain.Utils;

namespace Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _db;

    public PedidoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Pedido pedido, CancellationToken ct = default)
    {
        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Pedido?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Pedidos.Include(p => p.Itens).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<List<Pedido>> ListAsync(PedidoStatus? status, CancellationToken ct = default)
    {
        var q = _db.Pedidos.Include(p => p.Itens).AsQueryable();

        if (status.HasValue)
            q = q.Where(p => p.Status == status);

        return await q.OrderByDescending(p => p.DataCriacao).ToListAsync(ct);
    }

    public async Task UpdateAsync(Pedido pedido, CancellationToken ct = default)
    {
        _db.Pedidos.Update(pedido);
        await _db.SaveChangesAsync(ct);
    }

    
    public async Task<PagedResult<Pedido>> ListPagedAsync(PedidoStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var baseQuery = _db.Pedidos.AsQueryable();

        if (status.HasValue)
            baseQuery = baseQuery.Where(p => p.Status == status.Value);

        var totalCount = await baseQuery.CountAsync(ct);

        var items = await baseQuery
            .Include(p => p.Itens)
            .OrderByDescending(p => p.DataCriacao)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Pedido>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

}
