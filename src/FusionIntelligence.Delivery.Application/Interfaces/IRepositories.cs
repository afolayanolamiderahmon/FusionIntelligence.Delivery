using FusionIntelligence.Delivery.Application.Common;
using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Domain.Enums;

namespace FusionIntelligence.Delivery.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken CancellationToken = default);
    Task<PagedResult<Order>> ListAsync(int page, int pageSize, OrderStatus? status, CancellationToken CancellationToken = default);
    Task AddAsync(Order order, CancellationToken CancellationToken = default);
    void Update(Order order);
}

public interface IAgentRepository
{
    Task<Agent?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Agent>> ListAsync(CancellationToken ct = default);
    Task AddAsync(Agent agent, CancellationToken CancellationToken = default);
    void Update(Agent agent);
    void Remove(Agent agent);
}


public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken CancellationToken = default);
}
