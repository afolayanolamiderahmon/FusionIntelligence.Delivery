# Fusion Intelligence — Delivery Management API

A small .NET 8 REST API for managing customer orders and assigning them to
delivery agents. Built for the Fusion Intelligence mid-level .NET assessment.

---

## Quick start

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# From the repo root
dotnet restore
dotnet build
dotnet run --project src/FusionIntelligence.Delivery.Api
```

The API starts on Swagger:

```
http://localhost:5080/swagger
```

The root URL `/` redirects there for convenience.


### Running the tests

```bash
dotnet test
```

Both test projects run entirely in-process against the EF Core in-memory
provider — no external database or container is required.

---

## Trying it out

1. **Get a token** — `POST /api/auth/login`

   ```json
   { "username": "admin", "password": "Password123!" }
   ```

   (Credentials live in `appsettings.json` under `DemoCredentials` and can be
   overridden with environment variables in the standard ASP.NET way.)

2. **Click the "Authorize" button** in Swagger and paste the `accessToken`.
3. **List agents** — `GET /api/agents` (four are seeded on startup).
4. **Create an order** — `POST /api/orders`
5. **Assign it** — `POST /api/orders/{id}/assign` with `{ "agentId": "<guid>" }`
6. **Move it along** — `PATCH /api/orders/{id}/status` with
   `{ "status": "InTransit" }` then `"Delivered"`.

---
## API Endpoints Overview
 🔐 Authentication
POST /api/auth/login
Auth: None
Purpose: Exchange user credentials for a JWT token

📦 Orders
GET /api/orders
Auth: None
Purpose: Get all orders (supports pagination and optional status filter)
GET /api/orders/{id}
Auth: None
Purpose: Get a single order by ID
POST /api/orders
Auth: JWT required
Purpose: Create a new order
POST /api/orders/{id}/assign
Auth: JWT required
Purpose: Assign or reassign an agent to an order
PATCH /api/orders/{id}/status
Auth: JWT required
Purpose: Update order status (move through workflow)

👷 Agents
GET /api/agents
Auth: None
Purpose: Get all agents
GET /api/agents/{id}
Auth: None
Purpose: Get a single agent by ID
POST /api/agents
Auth: JWT required
Purpose: Create a new agent
PUT /api/agents/{id}
Auth: JWT required
Purpose: Update an existing agent
DELETE /api/agents/{id}
Auth: JWT required
Purpose: Delete an agent
🔐 Authentication Rule

All endpoints that are:

POST
PUT
PATCH
DELETE

👉 Require a valid Bearer JWT token

### Order lifecycle

```
Created ──► Assigned ──► InTransit ──► Delivered
   │            │
   ▼            ▼
Cancelled   Cancelled
```

Anything not on that graph returns **HTTP 409 Conflict** with a
ProblemDetails body explaining why. Moving into `InTransit` or `Delivered`
also requires an assigned agent.

### Error shape

Errors follow **RFC 7807 `application/problem+json`**:

```json
{
  "type": "https://httpstatuses.io/409",
  "title": "Invalid Status Transition",
  "status": 409,
  "detail": "Cannot transition order from Created to Delivered.",
  "traceId": "0HMV..."
}
```

| Scenario                              | HTTP |
| ------------------------------------- | ---- |
| Entity not found                      | 404  |
| Invalid status transition             | 409  |
| Invalid assignment (e.g. inactive agent, terminal status) | 409 |
| Validation / bad input                | 400  |
| Missing or invalid JWT on write       | 401  |


---

## Architecture

The codebase follows a light **Clean Architecture** layering. Each layer has
a single job and depends only on layers below it:

```
┌─────────────────────────────────────────────────────────┐
│   FusionIntelligence.Delivery.Api                       │
│     Controllers, middleware, Program.cs, Swagger, JWT   │
└──────────────────────────┬──────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────┐
│   FusionIntelligence.Delivery.Infrastructure            │
│     EF Core DbContext, repositories, JWT service, seed  │
└──────────────────────────┬──────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────┐
│   FusionIntelligence.Delivery.Application               │
│     DTOs, service interfaces & implementations,         │
│     repository interfaces, mapping                      │
└──────────────────────────┬──────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────┐
│   FusionIntelligence.Delivery.Domain                    │
│     Order, DeliveryAgent, OrderStatus, domain exceptions│
└─────────────────────────────────────────────────────────┘
```

- **Domain** has zero dependencies. `Order` and `DeliveryAgent` are rich
  domain models — their constructors validate input and all state changes go
  through methods (`AssignTo`, `TransitionTo`) that enforce invariants. This
  means callers literally cannot put an order into an illegal state.
- **Application** holds the orchestration: services coordinate repositories
  and domain entities, and declare the interfaces Infrastructure must
  implement.
- **Infrastructure** plugs in EF Core, JWT issuance, and seeding.
- **Api** is the thin outer shell — controllers, pipeline, and composition.

### Key design choices

- **Rich domain model over anemic DTOs.** The order lifecycle and assignment
  rules are in the entity itself. Services can't accidentally bypass them.
  The transition matrix is also exposed as a pure static function
  (`Order.IsValidTransition`) which the unit tests exercise exhaustively.
- **Repository + Unit-of-Work** around EF Core. This keeps services free of
  EF-specific types and makes them straightforward to unit-test with Moq
  (see `OrderServiceTests`). The overhead is small and worth it.
- **In-memory EF Core provider** (`UseInMemoryDatabase`). The assessment
  calls for EF Core with SQL Server or SQLite — the in-memory provider
  satisfies the EF Core model + repository pattern, keeps reviewer setup to
  a single `dotnet run`, and is the one change line in
  `InfrastructureServiceCollectionExtensions.AddInfrastructure` to swap for
  SQLite or SQL Server in production.
- **Problem Details** for errors. One middleware translates domain
  exceptions into consistent 4xx responses. Controllers stay free of
  try/catch noise.
- **JWT auth with demo credentials** bound from config. Write endpoints
  carry `[Authorize]`; reads are public, which matches the spec wording
  ("protect all write endpoints").
- **Seed data on startup** so the API is useful immediately — four agents,
  one deliberately inactive so the "cannot assign to inactive agent" rule is
  reachable via Swagger without extra setup.
- **Swagger has Bearer auth wired in**, so the reviewer can paste the token
  once and hit every endpoint from the UI.

---

## Trade-offs and deliberate omissions

These are decisions I'd revisit for a production deployment:

| Choice                                | Why                                                                                              | What I'd change for prod                                                 |
| ------------------------------------- | ------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------ |
| EF Core **in-memory** provider        | Zero-setup for the reviewer; the EF Core model itself is provider-agnostic                       | Swap to SQLite or SQL Server, add `dotnet ef migrations` to source       |
| Single demo user in config            | Spec called for *lightweight* auth                                                                | Real user store with hashed passwords, refresh tokens, role policies     |
| No FluentValidation                   | DataAnnotations cover the small request surface here; avoids a dependency for little gain        | Introduce FluentValidation once request shapes get complex                |
| No MediatR / CQRS                     | Services are small and readable; CQRS would be abstraction for abstraction's sake at this size   | Introduce it once the use-case count climbs and cross-cutting needs emerge |
| Manual mapping extensions             | Explicit, reflection-free, and easy to audit at this size                                        | Introduce AutoMapper/Mapster if mappings grow beyond a few dozen          |
| Default `Microsoft.Extensions.Logging` | Works out of the box; good enough for the assessment                                             | Serilog with structured sinks (console + file + Seq / Elastic)            |
| No rate limiting / CORS / HTTPS redir | Not requested; easy to add with built-in middleware                                               | Add `AddRateLimiter`, a CORS policy, and `UseHttpsRedirection`            |
| No Redis caching                      | Listed as optional; adds infra with limited value on a dataset this size                         | Add `IDistributedCache` around read endpoints once read volume justifies it |

### What the tests cover

- **Unit tests** (`FusionIntelligence.Delivery.UnitTests`):
  - The complete transition matrix (valid and forbidden edges) in `OrderTransitionTests`.
  - Assignment rules: inactive agents, delivered/cancelled orders, reassignment
    while in-transit.
  - `OrderService` orchestration: happy path, missing-entity 404s, invalid
    transitions not reaching the database, page-size clamping.
- **Integration tests** (`FusionIntelligence.Delivery.IntegrationTests`):
  - Anonymous writes are rejected with 401.
  - Anonymous reads work.
  - Full create → assign → in-transit → delivered round-trip over real HTTP.
  - Reassigning a delivered order returns 409.
  - Invalid status transition over HTTP returns 409.

The integration tests use `WebApplicationFactory<Program>` and replace the
registered `AppDbContext` with an isolated in-memory database per fixture
instance, so runs are independent.

---

## Project layout

```
FusionIntelligence.Delivery.sln
├── src/
│   ├── FusionIntelligence.Delivery.Domain/         # entities, enums, exceptions
│   ├── FusionIntelligence.Delivery.Application/    # DTOs, interfaces, services, mappings
│   ├── FusionIntelligence.Delivery.Infrastructure/ # EF Core, repositories, JWT, seed, DI
│   └── FusionIntelligence.Delivery.Api/            # controllers, middleware, Program.cs
├── tests/
│   ├── FusionIntelligence.Delivery.UnitTests/
│   └── FusionIntelligence.Delivery.IntegrationTests/
├── Dockerfile
├── .dockerignore
├── .gitignore
└── README.md
```
