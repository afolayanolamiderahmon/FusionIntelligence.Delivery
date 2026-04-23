using FusionIntelligence.Delivery.Domain.Entities;
using FusionIntelligence.Delivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FusionIntelligence.Delivery.Infrastructure.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken CancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
                                          .CreateLogger(nameof(DatabaseSeeder));

        await db.Database.EnsureCreatedAsync(CancellationToken);

        if (await db.Agents.AnyAsync(CancellationToken))
        {
            logger.LogInformation("Seed skipped: agents already present.");
            return;
        }

        var agents = new[]
        {
            new Agent("Ada Okafor"),
            new Agent("Tunde Bello"),
            new Agent("Chioma Nwosu"),
            new Agent("Musa Ibrahim", isActive: false) 
        };

        await db.Agents.AddRangeAsync(agents, CancellationToken);
        await db.SaveChangesAsync(CancellationToken);
        logger.LogInformation("Seeded {Count} agents.", agents.Length);
    }
}
