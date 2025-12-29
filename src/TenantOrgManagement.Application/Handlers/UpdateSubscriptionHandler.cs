using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record UpdateSubscriptionCommand(
    Guid TenantId,
    string PlanId,
    SubscriptionStatus Status,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd);

public sealed class UpdateSubscriptionHandler
{
    private readonly ITenantRepository _tenantRepository;

    public UpdateSubscriptionHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task HandleAsync(UpdateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(new TenantId(command.TenantId), cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        tenant.UpdateSubscription(command.PlanId, command.Status, command.PeriodStart, command.PeriodEnd);
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
