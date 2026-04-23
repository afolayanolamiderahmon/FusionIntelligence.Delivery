using FusionIntelligence.Delivery.Application.Interfaces;
using FusionIntelligence.Delivery.Application.Services;
using FusionIntelligence.Delivery.Infrastructure.Auth;
using FusionIntelligence.Delivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FusionIntelligence.Delivery.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
       
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseInMemoryDatabase("FusionIntelligence.Delivery"));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAgentService, AgentService>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<DemoCredentialsOptions>(configuration.GetSection(DemoCredentialsOptions.SectionName));
        services.AddSingleton<IAuthService, JwtTokenService>();

        return services;
    }
}
