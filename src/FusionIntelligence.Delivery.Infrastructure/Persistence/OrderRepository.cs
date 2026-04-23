using FusionIntelligence.Delivery.Application.Common;
using FusionIntelligence.Delivery.Application.Interfaces;
using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FusionIntelligence.Delivery.Infrastructure.Persistence;

internal sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;

    public OrderRepository(AppDbContext db) => _db = db;

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Orders
           .Include(o => o.AssignedAgent)
           .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<PagedResult<Order>> ListAsync(
        int page, int pageSize, OrderStatus? status, CancellationToken ct = default)
    {
        var query = _db.Orders
            .Include(o => o.AssignedAgent)
            .AsNoTracking()
            .AsQueryable();

        if (status is not null)
            query = query.Where(o => o.Status == status);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Order>(items, page, pageSize, total);
    }

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await _db.Orders.AddAsync(order, ct);

    public void Update(Order order) => _db.Orders.Update(order);
}
