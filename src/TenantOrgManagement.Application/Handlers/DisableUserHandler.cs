using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record DisableUserCommand(
    Guid TenantId,
    Guid UserId);

public sealed class DisableUserHandler
{
    private readonly ITenantRepository _tenantRepository;

    public DisableUserHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task HandleAsync(DisableUserCommand command, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(new TenantId(command.TenantId), cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        tenant.DisableMembership(new UserId(command.UserId));
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
