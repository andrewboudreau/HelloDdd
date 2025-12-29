using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record CreateSubscriptionCommand(
    string TenantName,
    string SubscriptionSlug,
    Guid OwnerUserId,
    string PlanId,
    string ExternalReference,
    SubscriptionStatus Status,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd);

public sealed class CreateSubscriptionHandler
{
    private readonly ITenantRepository _tenantRepository;

    public CreateSubscriptionHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<TenantId> HandleAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var tenantId = TenantId.New();
        var subscriptionId = SubscriptionId.New();
        var slug = Slug.Create(command.SubscriptionSlug);

        var subscription = Subscription.Create(
            subscriptionId,
            command.PlanId,
            command.Status,
            command.ExternalReference,
            slug,
            command.PeriodStart,
            command.PeriodEnd);

        var entitlements = Entitlements.ForPlan(command.PlanId);
        var ownerId = new UserId(command.OwnerUserId);

        var tenant = Tenant.Create(
            tenantId,
            command.TenantName,
            slug,
            subscription,
            entitlements,
            ownerId);

        await _tenantRepository.AddAsync(tenant, cancellationToken);
        return tenantId;
    }
}
