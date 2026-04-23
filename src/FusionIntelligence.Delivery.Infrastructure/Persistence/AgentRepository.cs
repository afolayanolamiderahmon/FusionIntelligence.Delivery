using FusionIntelligence.Delivery.Application.Interfaces;
using FusionIntelligence.Delivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FusionIntelligence.Delivery.Infrastructure.Persistence;

internal sealed class AgentRepository : IAgentRepository
{
    private readonly AppDbContext _db;

    public AgentRepository(AppDbContext db) => _db = db;

    public Task<Agent?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Agents.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Agent>> ListAsync(CancellationToken ct = default) =>
        await _db.Agents.AsNoTracking().OrderBy(a => a.Name).ToListAsync(ct);

    public async Task AddAsync(Agent agent, CancellationToken ct = default) =>
        await _db.Agents.AddAsync(agent, ct);

    public void Update(Agent agent) => _db.Agents.Update(agent);

    public void Remove(Agent agent) => _db.Agents.Remove(agent);
}
