---
layout: default
title: Home
nav_order: 1
description: "TenantOrgManagement - A multi-tenant organization management system built with Domain-Driven Design"
permalink: /
---

# TenantOrgManagement

A multi-tenant SaaS platform for organization management built with **Domain-Driven Design** principles.
{: .fs-6 .fw-300 }

[Get Started]({% link getting-started.md %}){: .btn .btn-primary .fs-5 .mb-4 .mb-md-0 .mr-2 }
[View on GitHub](https://github.com/yourusername/HelloDdd){: .btn .fs-5 .mb-4 .mb-md-0 }

---

## Overview

TenantOrgManagement is a .NET 10.0 application that demonstrates clean architecture and Domain-Driven Design patterns for building multi-tenant SaaS applications.

### Key Features

- **Multi-tenant Architecture** - Isolated tenant data with subscription-based access control
- **Subscription Management** - Tiered plans (Free, Pro, Enterprise) with entitlements
- **User Memberships** - Role-based access with Owner, Admin, Scheduler, and Member roles
- **Invitation System** - Email-based invitations with TTL and status tracking
- **Location Management** - Organizational locations constrained by subscription tier

### Tech Stack

| Component | Technology |
|:----------|:-----------|
| Language | C# (.NET 10.0) |
| Framework | ASP.NET Core Minimal APIs |
| ORM | Entity Framework Core 10.0 |
| Database | PostgreSQL |
| Testing | xUnit with In-Memory EF Core |
| Architecture | Domain-Driven Design + Clean Architecture |

## Architecture Layers

```
┌─────────────────────────────────────────────────────────────┐
│                         API Layer                           │
│              (ASP.NET Core Minimal APIs)                    │
├─────────────────────────────────────────────────────────────┤
│                    Application Layer                        │
│              (Command Handlers, Abstractions)               │
├─────────────────────────────────────────────────────────────┤
│                    Infrastructure Layer                     │
│              (EF Core, Repositories, Clock)                 │
├─────────────────────────────────────────────────────────────┤
│                      Domain Layer                           │
│        (Entities, Value Objects, Business Rules)            │
└─────────────────────────────────────────────────────────────┘
```

## Quick Links

- [Getting Started]({% link getting-started.md %}) - Setup and run the project
- [Architecture]({% link architecture.md %}) - System design and patterns
- [API Reference]({% link api.md %}) - REST API endpoints
- [Domain Model]({% link domain.md %}) - Entities and business rules

## Subscription Tiers

| Tier | Max Locations | Max Users |
|:-----|:--------------|:----------|
| Free | 1 | 5 |
| Pro | 10 | 50 |
| Enterprise | 100 | 1000 |

## License

This project is available under the MIT License.
