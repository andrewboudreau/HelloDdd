using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record AddMembershipCommand(
    Guid TenantId,
    Guid UserId,
    Role Role);

public sealed class AddMembershipHandler
{
    private readonly ITenantRepository _tenantRepository;

    public AddMembershipHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task HandleAsync(AddMembershipCommand command, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(new TenantId(command.TenantId), cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        tenant.AddMembership(new UserId(command.UserId), command.Role);
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
