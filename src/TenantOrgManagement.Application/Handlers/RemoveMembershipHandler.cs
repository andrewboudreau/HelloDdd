using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record RemoveMembershipCommand(
    Guid TenantId,
    Guid UserId);

public sealed class RemoveMembershipHandler
{
    private readonly ITenantRepository _tenantRepository;

    public RemoveMembershipHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task HandleAsync(RemoveMembershipCommand command, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(new TenantId(command.TenantId), cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        tenant.RemoveMembership(new UserId(command.UserId));
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
