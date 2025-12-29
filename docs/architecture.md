---
layout: default
title: Architecture
nav_order: 3
---

# Architecture

TenantOrgManagement follows **Domain-Driven Design** with **Clean Architecture** principles.

## Layers

### Domain Layer
{: .text-purple-000 }

The innermost layer containing pure business logic with **zero external dependencies**.

**Contents:**
- **Entities**: Tenant (aggregate root), Subscription, Membership, Invitation, Location
- **Value Objects**: TenantId, UserId, Slug, Entitlements
- **Enums**: Role, MembershipStatus, InvitationStatus, SubscriptionStatus
- **Exceptions**: DomainException for business rule violations

### Application Layer
{: .text-blue-000 }

Orchestrates domain operations through command handlers.

**Contents:**
- **Abstractions**: ITenantRepository, ILocationRepository, IClock
- **Handlers**: One handler per use case (CreateSubscription, InviteUser, etc.)

### Infrastructure Layer
{: .text-green-000 }

Implements external concerns like data persistence.

**Contents:**
- **Persistence**: TenantOrgDbContext, TenantRepository, LocationRepository
- **Services**: SystemClock

### API Layer
{: .text-yellow-000 }

HTTP entry point using ASP.NET Core Minimal APIs.

**Contents:**
- Endpoint definitions in Program.cs
- Request/Response DTOs
- Error handling middleware

## System Flow

```
┌─────────────┐    HTTP     ┌─────────────────┐
│   Client    │ ──────────► │  API (Program)  │
└─────────────┘             └────────┬────────┘
                                     │
                                     ▼
                            ┌─────────────────┐
                            │ Command Handler │
                            │  (Application)  │
                            └────────┬────────┘
                                     │
                    ┌────────────────┼────────────────┐
                    │                │                │
                    ▼                ▼                ▼
           ┌──────────────┐  ┌─────────────┐  ┌─────────────┐
           │ ITenantRepo  │  │ IClock      │  │ Other Repos │
           └──────┬───────┘  └──────┬──────┘  └──────┬──────┘
                  │                 │                │
                  ▼                 ▼                ▼
           ┌──────────────┐  ┌─────────────┐  ┌─────────────┐
           │TenantRepo    │  │ SystemClock │  │ LocationRepo│
           │(EF Core)     │  │             │  │ (EF Core)   │
           └──────┬───────┘  └─────────────┘  └──────┬──────┘
                  │                                  │
                  └──────────────┬───────────────────┘
                                 ▼
                        ┌─────────────────┐
                        │   PostgreSQL    │
                        └─────────────────┘
```

## Key Design Decisions

### Aggregate Pattern

**Tenant** is the aggregate root. All modifications to memberships, invitations, and subscriptions go through the Tenant entity.

```csharp
// Correct: Go through aggregate
tenant.AddMembership(userId, Role.Member);

// Wrong: Direct modification (not possible by design)
membership.Role = Role.Admin;
```

### Strongly-Typed IDs

Each entity has a dedicated ID type to prevent accidental ID mix-ups:

```csharp
public readonly record struct TenantId(Guid Value);
public readonly record struct UserId(Guid Value);
public readonly record struct InvitationId(Guid Value);
```

### Owned Entities

EF Core **owned entities** are used for value-object-like entities:

| Entity | Relationship |
|:-------|:-------------|
| Subscription | Owned by Tenant (1:1, same table) |
| Membership | Owned collection (separate table) |
| Invitation | Owned collection (separate table) |
| Location | Separate aggregate (foreign key) |

## Design Patterns

### Command Handler Pattern

Each use case has a dedicated handler:

```csharp
public sealed record InviteUserCommand(
    Guid TenantId,
    string Email,
    Role Role);

public sealed class InviteUserHandler(
    ITenantRepository repo,
    IClock clock)
{
    public async Task<InvitationId> Handle(InviteUserCommand cmd)
    {
        var tenant = await repo.GetByIdAsync(new TenantId(cmd.TenantId));
        var invitation = tenant.InviteUser(cmd.Email, cmd.Role, clock.UtcNow);
        await repo.SaveChangesAsync();
        return invitation.Id;
    }
}
```

### Factory Method Pattern

Entities are created through static factory methods that enforce invariants:

```csharp
public static Tenant Create(
    string name,
    Slug slug,
    Subscription subscription,
    UserId ownerId)
{
    var tenant = new Tenant
    {
        Id = new TenantId(Guid.NewGuid()),
        Name = name,
        Slug = slug,
        Subscription = subscription
    };

    // Invariant: Every tenant must have an owner
    tenant.AddMembership(ownerId, Role.TenantOwner);

    return tenant;
}
```

### Repository Pattern

Abstractions in Application layer, implementations in Infrastructure:

```csharp
// Application layer
public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(TenantId id);
    Task AddAsync(Tenant tenant);
    Task SaveChangesAsync();
}

// Infrastructure layer
public class TenantRepository : ITenantRepository
{
    private readonly TenantOrgDbContext _context;
    // ... EF Core implementation
}
```

## Directory Structure

```
src/
├── TenantOrgManagement.Domain/
│   ├── Entities/
│   │   ├── Tenant.cs          # Aggregate root
│   │   ├── Subscription.cs
│   │   ├── Membership.cs
│   │   ├── Invitation.cs
│   │   └── Location.cs
│   ├── ValueObjects/
│   │   ├── TenantId.cs
│   │   ├── Slug.cs
│   │   └── Entitlements.cs
│   ├── Enums/
│   │   ├── Role.cs
│   │   └── ...
│   └── Exceptions/
│       └── DomainException.cs
│
├── TenantOrgManagement.Application/
│   ├── Abstractions/
│   │   ├── ITenantRepository.cs
│   │   └── IClock.cs
│   └── Handlers/
│       ├── CreateSubscriptionHandler.cs
│       ├── InviteUserHandler.cs
│       └── ...
│
├── TenantOrgManagement.Infrastructure/
│   └── Persistence/
│       ├── TenantOrgDbContext.cs
│       ├── TenantRepository.cs
│       └── SystemClock.cs
│
└── TenantOrgManagement.Api/
    └── Program.cs
```
