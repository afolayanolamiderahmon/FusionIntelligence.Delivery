using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FusionIntelligence.Delivery.Application.Common;
using FusionIntelligence.Delivery.Application.DTOs;
using FusionIntelligence.Delivery.Domain.Enums;
using FusionIntelligence.Delivery.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FusionIntelligence.Delivery.IntegrationTests;


public class OrdersApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public OrdersApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> CreateAuthorizedClientAsync()
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest
            {
                Username = "admin",
                Password = "Password123!"
            });
        login.EnsureSuccessStatusCode();

        var token = await login.Content.ReadFromJsonAsync<TokenResponse>();
        token.Should().NotBeNull();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    [Fact]
    public async Task Unauthorized_POST_to_orders_returns_401()
    {
        var client = _factory.CreateClient();

        var res = await client.PostAsJsonAsync("/api/orders",
             new CreateOrderRequest
             {
                 CustomerName = "A",
                 PickupLocation = "B",
                 DropoffLocation = "C"
             });

        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_orders_is_public_and_returns_paged_result()
    {
        var client = _factory.CreateClient();

        var res = await client.GetAsync("/api/orders?page=1&pageSize=5");

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var paged = await res.Content.ReadFromJsonAsync<PagedResult<OrderResponse>>();
        paged.Should().NotBeNull();
        paged!.Page.Should().Be(1);
        paged.PageSize.Should().Be(5);
    }

    [Fact]
    public async Task End_to_end_happy_path_Create_Assign_Transit_Deliver()
    {
        var client = await CreateAuthorizedClientAsync();

        // 1. Create an order
        var createRes = await client.PostAsJsonAsync("/api/orders",
             new CreateOrderRequest
             {
                 CustomerName = "Alice",
                 PickupLocation = "Pickup St",
                 DropoffLocation = "Dropoff Ave"
             });
        createRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await createRes.Content.ReadFromJsonAsync<OrderResponse>();
        order!.Status.Should().Be(OrderStatus.Created);

        // 2. Pick an active seeded agent
        var agentsRes = await client.GetAsync("/api/agents");
        agentsRes.EnsureSuccessStatusCode();
        var agents = await agentsRes.Content.ReadFromJsonAsync<List<AgentResponse>>();
        var activeAgent = agents!.First(a => a.IsActive);

        // 3. Assign
         var assignRes = await client.PostAsJsonAsync($"/api/orders/{order.Id}/assign",
         new AssignOrderRequest
         {
         AgentId = activeAgent.Id
         });
        assignRes.EnsureSuccessStatusCode();
        var assigned = await assignRes.Content.ReadFromJsonAsync<OrderResponse>();
        assigned!.Status.Should().Be(OrderStatus.Assigned);
        assigned.AssignedAgentId.Should().Be(activeAgent.Id);

        // 4. InTransit
        var transitRes = await client.PatchAsJsonAsync($"/api/orders/{order.Id}/status",
            new UpdateOrderStatusRequest
            {
                Status = OrderStatus.InTransit
            });
        transitRes.EnsureSuccessStatusCode();

        // 5. Delivered
        var deliveredRes = await client.PatchAsJsonAsync($"/api/orders/{order.Id}/status",
            new UpdateOrderStatusRequest{Status = OrderStatus.Delivered});
        deliveredRes.EnsureSuccessStatusCode();
        var delivered = await deliveredRes.Content.ReadFromJsonAsync<OrderResponse>();
        delivered!.Status.Should().Be(OrderStatus.Delivered);

        // 6. Cannot reassign a delivered order — should come back as 409 Conflict.
        var reassign = await client.PostAsJsonAsync($"/api/orders/{order.Id}/assign",
            new AssignOrderRequest{ AgentId = activeAgent.Id });
        reassign.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Invalid_status_transition_returns_409()
    {
        var client = await CreateAuthorizedClientAsync();

        var create = await client.PostAsJsonAsync("/api/orders",
            new CreateOrderRequest
            {
                CustomerName = "Carl",
                PickupLocation = "P",
                DropoffLocation = "D"
            });
        var order = await create.Content.ReadFromJsonAsync<OrderResponse>();

        // Created → Delivered is not a legal transition.
        var res = await client.PatchAsJsonAsync($"/api/orders/{order!.Id}/status",
            new UpdateOrderStatusRequest{ Status = OrderStatus.Delivered });

        res.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                         || d.ServiceType == typeof(AppDbContext))
                .ToList();

            foreach (var d in descriptors) services.Remove(d);

            services.AddDbContext<AppDbContext>(opts =>
                opts.UseInMemoryDatabase(_dbName));
        });
    }
}
