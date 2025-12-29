# ARCHITECTURE.md

## Tech Stack
- **Language**: C# (.NET 10.0)
- **Framework**: ASP.NET Core Minimal APIs
- **ORM**: Entity Framework Core 10.0
- **Database**: PostgreSQL (via Npgsql.EntityFrameworkCore.PostgreSQL)
- **Testing**: xUnit 2.9.3 with EF Core In-Memory provider
- **Architecture**: Domain-Driven Design (DDD) with Clean Architecture layers

## Directory Structure
```
HelloDdd/
├── src/
│   ├── TenantOrgManagement.Domain/          # Pure domain logic (no external dependencies)
│   │   ├── Entities/                        # Aggregate roots and entities
│   │   │   ├── Tenant.cs                    # Aggregate root (lines 10-180)
│   │   │   ├── Subscription.cs              # Owned entity (lines 7-53)
│   │   │   ├── Membership.cs                # Owned entity (lines 6-26)
│   │   │   ├── Invitation.cs                # Owned entity (lines 7-42)
│   │   │   └── Location.cs                  # Entity (lines 6-29)
│   │   ├── ValueObjects/                    # Immutable value types
│   │   │   ├── TenantId.cs, UserId.cs, etc. # Strongly-typed IDs
│   │   │   ├── Slug.cs                      # URL-safe identifier
│   │   │   └── Entitlements.cs              # Subscription tier limits (lines 3-19)
│   │   ├── Enums/                           # Domain enumerations
│   │   │   ├── Role.cs                      # TenantOwner, TenantAdmin, Scheduler, Member
│   │   │   ├── MembershipStatus.cs          # Active, Disabled
│   │   │   ├── InvitationStatus.cs          # Pending, Accepted, Expired, Revoked
│   │   │   └── SubscriptionStatus.cs        # Trialing, Active, PastDue, Canceled
│   │   └── Exceptions/
│   │       └── DomainException.cs           # Business rule violation exception
│   │
│   ├── TenantOrgManagement.Application/     # Use cases and orchestration
│   │   ├── Abstractions/                    # Interfaces
│   │   │   ├── ITenantRepository.cs         # Tenant persistence contract
│   │   │   ├── ILocationRepository.cs       # Location persistence contract
│   │   │   └── IClock.cs                    # Time abstraction
│   │   └── Handlers/                        # Command handlers
│   │       ├── CreateSubscriptionHandler.cs # Create tenant + subscription
│   │       ├── CreateLocationHandler.cs     # Add location (enforces MaxSchedules)
│   │       ├── InviteUserHandler.cs         # Send invitation
│   │       ├── AddMembershipHandler.cs      # Direct membership
│   │       ├── AcceptInviteHandler.cs       # Accept invitation
│   │       ├── AssignRoleHandler.cs         # Change role
│   │       ├── DisableUserHandler.cs        # Disable membership
│   │       ├── RemoveMembershipHandler.cs   # Remove membership
│   │       └── UpdateSubscriptionHandler.cs # Update plan/status
│   │
│   ├── TenantOrgManagement.Infrastructure/  # External concerns
│   │   └── Persistence/
│   │       ├── TenantOrgDbContext.cs        # EF Core DbContext (lines 6-63)
│   │       ├── TenantRepository.cs          # ITenantRepository impl (lines 10-38)
│   │       ├── LocationRepository.cs        # ILocationRepository impl
│   │       └── SystemClock.cs               # IClock implementation
│   │
│   └── TenantOrgManagement.Api/             # HTTP entry point
│       └── Program.cs                       # Minimal API endpoints (lines 1-251)
│
├── tests/
│   └── TenantOrgManagement.Tests/
│       └── TenantDomainTests.cs             # Domain unit tests (lines 1-130)
│
└── HelloDdd.sln                             # Visual Studio solution
```

## Key Architectural Decisions

### DDD Aggregate Pattern <!-- #aggregate-pattern -->
**Context**: Need to enforce complex business rules around tenant membership limits
**Decision**: Tenant is the aggregate root; Membership, Invitation, and Subscription are owned entities
**Rationale**: All user limit checks and business rules are enforced through Tenant methods
**Consequences**: Cannot modify memberships directly; must go through Tenant aggregate

### Clean Architecture Layers <!-- #clean-architecture -->
**Context**: Need separation of concerns and testability
**Decision**: Four layers - Domain, Application, Infrastructure, API
**Rationale**: Domain has zero dependencies; Application defines interfaces; Infrastructure implements them
**Consequences**: More files/projects but highly testable and maintainable

### Strongly-Typed IDs <!-- #typed-ids -->
**Context**: Prevent mixing up different ID types (TenantId vs UserId)
**Decision**: Each entity has its own ID value object wrapping a Guid
**Rationale**: Compile-time safety against ID misuse
**Consequences**: Slightly more boilerplate but type-safe API

## Component Architecture

### Tenant Aggregate Structure <!-- #tenant-aggregate -->
```csharp
// src/TenantOrgManagement.Domain/Entities/Tenant.cs
class Tenant { /* lines 10-180 */ }
  // Properties: Id, Name, Slug, Subscription, Entitlements
  // Collections: _memberships, _invitations
  // Factory: Create(name, slug, subscription, ownerId)
  // Methods: AddMembership, InviteUser, AcceptInvite, AssignRole,
  //          DisableMembership, RemoveMembership, UpdateSubscription
```

### Entitlements Value Object <!-- #entitlements -->
```csharp
// src/TenantOrgManagement.Domain/ValueObjects/Entitlements.cs (lines 3-19)
record Entitlements(int MaxSchedules, int MaxUsers)
  // Static: FreeTier (1, 5), ProTier (10, 50), EnterpriseTier (100, 1000)
```

### DbContext Configuration <!-- #dbcontext -->
```csharp
// src/TenantOrgManagement.Infrastructure/Persistence/TenantOrgDbContext.cs (lines 6-63)
class TenantOrgDbContext : DbContext
  // Owned entity: Subscription (flattened into Tenant table)
  // Owned collections: Memberships, Invitations
  // Separate table: Locations
  // Value converters: Slug, strongly-typed IDs
```

## System Flow Diagram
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
           │ (Abstraction)│  │(Abstraction)│  │             │
           └──────┬───────┘  └──────┬──────┘  └──────┬──────┘
                  │                 │                │
                  ▼                 ▼                ▼
           ┌──────────────┐  ┌─────────────┐  ┌─────────────┐
           │TenantRepo    │  │ SystemClock │  │ LocationRepo│
           │(Infra)       │  │ (Infra)     │  │ (Infra)     │
           └──────┬───────┘  └─────────────┘  └──────┬──────┘
                  │                                  │
                  └──────────────┬───────────────────┘
                                 ▼
                        ┌─────────────────┐
                        │  TenantOrgDb    │
                        │  (PostgreSQL)   │
                        └─────────────────┘
```

## Common Patterns

### Command Handler Pattern <!-- #command-handler -->
**When to use**: Any operation that modifies state
**Implementation**:
```csharp
public sealed record CreateXCommand(/* parameters */);

public sealed class CreateXHandler(IRepository repo, IClock clock) {
    public async Task<ResultId> Handle(CreateXCommand cmd) {
        var entity = Entity.Create(cmd.Param1, cmd.Param2);
        await repo.AddAsync(entity);
        await repo.SaveChangesAsync();
        return entity.Id;
    }
}
```

### Domain Factory Method <!-- #factory-method -->
**When to use**: Creating new entities with invariants
**Implementation**:
```csharp
// In Entity class
public static Entity Create(Param1 p1, Param2 p2) {
    // Validate invariants
    if (p1 is null) throw new DomainException("...");
    return new Entity { Id = new EntityId(Guid.NewGuid()), P1 = p1, P2 = p2 };
}
```

### Repository Pattern <!-- #repository -->
**When to use**: Data access for aggregates
**Implementation**: Interface in Application layer, EF Core implementation in Infrastructure

## API Endpoints
```
POST /tenants                                    → CreateSubscriptionHandler
POST /tenants/{tenantId}/locations               → CreateLocationHandler
POST /tenants/{tenantId}/invitations             → InviteUserHandler
POST /tenants/{tenantId}/memberships             → AddMembershipHandler
POST /tenants/{tenantId}/invitations/{id}/accept → AcceptInviteHandler
POST /tenants/{tenantId}/memberships/{userId}/role → AssignRoleHandler
POST /tenants/{tenantId}/memberships/{userId}/disable → DisableUserHandler
DELETE /tenants/{tenantId}/memberships/{userId}  → RemoveMembershipHandler
POST /tenants/{tenantId}/subscription            → UpdateSubscriptionHandler
```

## Keywords <!-- #keywords -->
- DDD, domain-driven design, clean architecture
- aggregate, entity, value object
- tenant, membership, subscription, invitation
- ASP.NET Core, minimal APIs, EF Core
- PostgreSQL, repository pattern
- command handler, CQRS
