---
layout: default
title: API Reference
nav_order: 4
---

# API Reference

All endpoints use JSON for request and response bodies.

## Base URL

```
http://localhost:5000
```

---

## Tenants

### Create Tenant with Subscription

Creates a new tenant with an initial subscription and owner membership.

```http
POST /tenants
```

**Request Body:**

```json
{
  "tenantName": "Acme Corp",
  "subscriptionSlug": "acme-corp",
  "ownerUserId": "550e8400-e29b-41d4-a716-446655440000",
  "planId": "pro",
  "externalReference": "stripe_sub_123",
  "status": "Active",
  "periodStart": "2025-01-01T00:00:00Z",
  "periodEnd": "2026-01-01T00:00:00Z"
}
```

| Field | Type | Description |
|:------|:-----|:------------|
| tenantName | string | Display name for the tenant |
| subscriptionSlug | string | URL-safe identifier |
| ownerUserId | uuid | User ID of the initial owner |
| planId | string | Subscription plan (free, pro, enterprise) |
| externalReference | string | External billing reference (e.g., Stripe ID) |
| status | enum | Trialing, Active, PastDue, Canceled |
| periodStart | datetime | Subscription period start |
| periodEnd | datetime | Subscription period end |

**Response:** `200 OK`

```json
{
  "tenantId": "123e4567-e89b-12d3-a456-426614174000"
}
```

---

### Update Subscription

```http
POST /tenants/{tenantId}/subscription
```

**Request Body:**

```json
{
  "planId": "enterprise",
  "status": "Active",
  "externalReference": "stripe_sub_456",
  "periodStart": "2025-01-01T00:00:00Z",
  "periodEnd": "2026-01-01T00:00:00Z"
}
```

**Response:** `200 OK`

---

## Locations

### Create Location

```http
POST /tenants/{tenantId}/locations
```

**Request Body:**

```json
{
  "name": "Headquarters",
  "slug": "headquarters"
}
```

**Response:** `200 OK`

```json
{
  "locationId": "789e0123-e89b-12d3-a456-426614174000"
}
```

{: .warning }
> Location count is limited by subscription tier (MaxSchedules entitlement).

---

## Memberships

### Add Membership

Directly adds a user as a member of the tenant.

```http
POST /tenants/{tenantId}/memberships
```

**Request Body:**

```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440001",
  "role": "Member"
}
```

| Role | Description |
|:-----|:------------|
| TenantOwner | Full administrative access |
| TenantAdmin | Administrative access |
| Scheduler | Can manage schedules |
| Member | Basic access |

**Response:** `200 OK`

---

### Assign Role

Changes a user's role within the tenant.

```http
POST /tenants/{tenantId}/memberships/{userId}/role
```

**Request Body:**

```json
{
  "role": "TenantAdmin"
}
```

**Response:** `200 OK`

---

### Disable Membership

Disables a user's membership (soft delete).

```http
POST /tenants/{tenantId}/memberships/{userId}/disable
```

**Response:** `200 OK`

{: .warning }
> Cannot disable the last TenantOwner.

---

### Remove Membership

Permanently removes a membership.

```http
DELETE /tenants/{tenantId}/memberships/{userId}
```

**Response:** `200 OK`

{: .warning }
> Cannot remove the last TenantOwner.

---

## Invitations

### Invite User

Sends an invitation to join the tenant.

```http
POST /tenants/{tenantId}/invitations
```

**Request Body:**

```json
{
  "email": "user@example.com",
  "role": "Member"
}
```

**Response:** `200 OK`

```json
{
  "invitationId": "abc12345-e89b-12d3-a456-426614174000"
}
```

{: .note }
> Invitations expire after 7 days by default.

---

### Accept Invitation

Accepts a pending invitation and creates a membership.

```http
POST /tenants/{tenantId}/invitations/{invitationId}/accept
```

**Request Body:**

```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440002"
}
```

**Response:** `200 OK`

---

## Error Responses

All endpoints return errors in this format:

```json
{
  "error": "Error message describing what went wrong"
}
```

**Common Error Codes:**

| Status | Description |
|:-------|:------------|
| 400 | Business rule violation (DomainException) |
| 404 | Tenant or resource not found |
| 500 | Internal server error |

**Example Error Responses:**

```json
// User limit exceeded
{
  "error": "Cannot add more users. Maximum user limit (5) reached for this subscription."
}

// Cannot remove last owner
{
  "error": "Cannot remove the last owner from the tenant."
}

// Location limit exceeded
{
  "error": "Cannot create more locations. Maximum schedule limit (1) reached."
}
```
