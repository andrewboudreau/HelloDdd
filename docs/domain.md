---
layout: default
title: Domain Model
nav_order: 5
---

# Domain Model

The domain layer contains all business logic and rules.

## Entities

### Tenant (Aggregate Root)

The central entity that owns memberships, invitations, and a subscription.

```csharp
public class Tenant
{
    public TenantId Id { get; }
    public string Name { get; }
    public Slug Slug { get; }
    public Subscription Subscription { get; }
    public Entitlements Entitlements { get; }
    public IReadOnlyCollection<Membership> Memberships { get; }
    public IReadOnlyCollection<Invitation> Invitations { get; }
}
```

**Factory Method:**
```csharp
Tenant.Create(name, slug, subscription, ownerId)
```

**Key Methods:**

| Method | Description |
|:-------|:------------|
| `AddMembership(userId, role)` | Adds a user with specified role |
| `InviteUser(email, role, now)` | Creates a pending invitation |
| `AcceptInvite(invitationId, userId)` | Converts invitation to membership |
| `AssignRole(userId, role)` | Changes a member's role |
| `DisableMembership(userId)` | Soft-deletes a membership |
| `RemoveMembership(userId)` | Permanently removes a membership |
| `UpdateSubscription(...)` | Updates subscription details |

---

### Subscription

Represents the billing plan and period.

```csharp
public class Subscription
{
    public SubscriptionId Id { get; }
    public string PlanId { get; }              // "free", "pro", "enterprise"
    public SubscriptionStatus Status { get; }
    public string ExternalReference { get; }   // Stripe ID, etc.
    public Slug Slug { get; }
    public DateTimeOffset PeriodStart { get; }
    public DateTimeOffset PeriodEnd { get; }
}
```

---

### Membership

Association between a user and a tenant.

```csharp
public class Membership
{
    public UserId UserId { get; }
    public Role Role { get; }
    public MembershipStatus Status { get; }
}
```

---

### Invitation

Pending invitation with TTL.

```csharp
public class Invitation
{
    public InvitationId Id { get; }
    public string Email { get; }
    public Role Role { get; }
    public InvitationStatus Status { get; }
    public DateTimeOffset ExpiresAt { get; }
}
```

**Invitation Flow:**
```
Pending ──► Accepted (creates Membership)
    │
    ├──► Expired (after TTL)
    │
    └──► Revoked (manually cancelled)
```

---

### Location

Organizational location belonging to a tenant.

```csharp
public class Location
{
    public LocationId Id { get; }
    public TenantId TenantId { get; }
    public string Name { get; }
    public Slug Slug { get; }
}
```

---

## Value Objects

### Strongly-Typed IDs

```csharp
public readonly record struct TenantId(Guid Value);
public readonly record struct UserId(Guid Value);
public readonly record struct SubscriptionId(Guid Value);
public readonly record struct InvitationId(Guid Value);
public readonly record struct LocationId(Guid Value);
```

### Slug

URL-safe identifier.

```csharp
public readonly record struct Slug(string Value);
// Example: "acme-corp", "headquarters"
```

### Entitlements

Subscription tier limits.

```csharp
public record Entitlements(int MaxSchedules, int MaxUsers);
```

**Pre-defined Tiers:**

| Tier | MaxSchedules | MaxUsers |
|:-----|:-------------|:---------|
| FreeTier | 1 | 5 |
| ProTier | 10 | 50 |
| EnterpriseTier | 100 | 1000 |

---

## Enums

### Role

```csharp
public enum Role
{
    TenantOwner,    // Full access, cannot be removed if last owner
    TenantAdmin,    // Administrative access
    Scheduler,      // Schedule management
    Member          // Basic access
}
```

### MembershipStatus

```csharp
public enum MembershipStatus
{
    Active,
    Disabled
}
```

### InvitationStatus

```csharp
public enum InvitationStatus
{
    Pending,
    Accepted,
    Expired,
    Revoked
}
```

### SubscriptionStatus

```csharp
public enum SubscriptionStatus
{
    Trialing,
    Active,
    PastDue,
    Canceled
}
```

---

## Business Rules

### User Limits

Active memberships + pending invitations cannot exceed `MaxUsers`.

```csharp
// Enforced in Tenant.AddMembership() and Tenant.InviteUser()
if (activeCount >= Entitlements.MaxUsers)
    throw new DomainException("Maximum user limit reached");
```

### Owner Protection

At least one TenantOwner must remain.

```csharp
// Enforced in Tenant.DisableMembership() and Tenant.RemoveMembership()
if (IsLastOwner(userId))
    throw new DomainException("Cannot remove the last owner");
```

### Location Limits

Location count cannot exceed `MaxSchedules`.

```csharp
// Enforced in CreateLocationHandler
if (locationCount >= tenant.Entitlements.MaxSchedules)
    throw new DomainException("Maximum schedule limit reached");
```

### Invitation Expiry

Invitations have a 7-day TTL by default.

```csharp
ExpiresAt = now.AddDays(7);
```

---

## Domain Exceptions

All business rule violations throw `DomainException`:

```csharp
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
```

The API layer catches these and returns `400 Bad Request` with the message.
