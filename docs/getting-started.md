---
layout: default
title: Getting Started
nav_order: 2
---

# Getting Started

This guide will help you set up and run TenantOrgManagement locally.

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (or Docker)
- Git

## Clone the Repository

```bash
git clone https://github.com/yourusername/HelloDdd.git
cd HelloDdd
```

## Database Setup

### Option 1: Local PostgreSQL

1. Install PostgreSQL
2. Create a database:
   ```sql
   CREATE DATABASE tenantorg;
   ```
3. Update connection string in `src/TenantOrgManagement.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=tenantorg;Username=postgres;Password=yourpassword"
     }
   }
   ```

### Option 2: Docker

```bash
docker run --name tenantorg-db -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=tenantorg -p 5432:5432 -d postgres:16
```

## Build and Run

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the API
dotnet run --project src/TenantOrgManagement.Api
```

The API will start at `http://localhost:5000` (or the configured port).

## Run Tests

```bash
dotnet test
```

Tests use an in-memory database, so no PostgreSQL setup is required.

## Project Structure

```
HelloDdd/
├── src/
│   ├── TenantOrgManagement.Domain/      # Business logic
│   ├── TenantOrgManagement.Application/ # Use cases
│   ├── TenantOrgManagement.Infrastructure/ # Data access
│   └── TenantOrgManagement.Api/         # HTTP endpoints
├── tests/
│   └── TenantOrgManagement.Tests/       # Unit tests
└── HelloDdd.sln
```

## First API Call

Create your first tenant with a subscription:

```bash
curl -X POST http://localhost:5000/tenants \
  -H "Content-Type: application/json" \
  -d '{
    "tenantName": "Acme Corp",
    "subscriptionSlug": "acme-corp",
    "ownerUserId": "550e8400-e29b-41d4-a716-446655440000",
    "planId": "pro",
    "externalReference": "stripe_sub_123",
    "status": "Active",
    "periodStart": "2025-01-01T00:00:00Z",
    "periodEnd": "2026-01-01T00:00:00Z"
  }'
```

## Next Steps

- [Architecture]({% link architecture.md %}) - Understand the system design
- [API Reference]({% link api.md %}) - Explore all endpoints
- [Domain Model]({% link domain.md %}) - Learn the business rules
