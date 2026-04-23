using FusionIntelligence.Delivery.Application.Interfaces;

namespace FusionIntelligence.Delivery.Infrastructure.Persistence;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public UnitOfWork(AppDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken CancellationToken = default) =>
        _db.SaveChangesAsync(CancellationToken);
}
