using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Application.Handlers;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;
using TenantOrgManagement.Infrastructure.Persistence;
using Xunit;

namespace TenantOrgManagement.Tests;

public sealed class TenantDomainTests
{
    [Fact]
    public void Tenant_Create_AddsOwnerMembership()
    {
        var subscription = Subscription.Create(
            SubscriptionId.New(),
            "free",
            SubscriptionStatus.Active,
            string.Empty,
            Slug.Create("demo-subscription"),
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddMonths(1));

        var tenant = Tenant.Create(
            TenantId.New(),
            "Demo Tenant",
            Slug.Create("demo-tenant"),
            subscription,
            new Entitlements(1, 5, false),
            UserId.New());

        Assert.Single(tenant.Memberships);
        Assert.Equal(Role.TenantOwner, Assert.Single(tenant.Memberships).Role);
    }

    [Fact]
    public void Tenant_InviteUser_RespectsUserLimit()
    {
        var subscription = Subscription.Create(
            SubscriptionId.New(),
            "free",
            SubscriptionStatus.Active,
            string.Empty,
            Slug.Create("demo-subscription"),
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddMonths(1));

        var tenant = Tenant.Create(
            TenantId.New(),
            "Demo Tenant",
            Slug.Create("demo-tenant"),
            subscription,
            new Entitlements(1, 1, false),
            UserId.New());

        Assert.Throws<DomainException>(() =>
            tenant.InviteUser(InvitationId.New(), "test@example.com", Role.Member, DateTimeOffset.UtcNow, TimeSpan.FromDays(1)));
    }

    [Fact]
    public void Tenant_DisableLastOwner_Throws()
    {
        var subscription = Subscription.Create(
            SubscriptionId.New(),
            "free",
            SubscriptionStatus.Active,
            string.Empty,
            Slug.Create("demo-subscription"),
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddMonths(1));

        var ownerId = UserId.New();
        var tenant = Tenant.Create(
            TenantId.New(),
            "Demo Tenant",
            Slug.Create("demo-tenant"),
            subscription,
            new Entitlements(1, 5, false),
            ownerId);

        Assert.Throws<DomainException>(() => tenant.DisableMembership(ownerId));
    }

    [Fact]
    public async Task CreateLocationHandler_EnforcesMaxSchedules()
    {
        var options = new DbContextOptionsBuilder<TenantOrgDbContext>()
            .UseInMemoryDatabase($"tenant-org-{Guid.NewGuid()}")
            .Options;

        await using var dbContext = new TenantOrgDbContext(options);

        var tenantRepository = new TenantRepository(dbContext);
        var locationRepository = new LocationRepository(dbContext);

        var subscription = Subscription.Create(
            SubscriptionId.New(),
            "free",
            SubscriptionStatus.Active,
            string.Empty,
            Slug.Create("demo-subscription"),
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddMonths(1));

        var tenantId = TenantId.New();
        var tenant = Tenant.Create(
            tenantId,
            "Demo Tenant",
            Slug.Create("demo-tenant"),
            subscription,
            new Entitlements(1, 5, false),
            UserId.New());

        await tenantRepository.AddAsync(tenant, CancellationToken.None);

        var handler = new CreateLocationHandler(tenantRepository, locationRepository);
        var command = new CreateLocationCommand(tenantId.Value, "Main Church", "main-church");

        await handler.HandleAsync(command, CancellationToken.None);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new CreateLocationCommand(tenantId.Value, "Second Church", "second-church"), CancellationToken.None));
    }
}
