using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record AssignRoleCommand(
    Guid TenantId,
    Guid UserId,
    Role Role);

public sealed class AssignRoleHandler
{
    private readonly ITenantRepository _tenantRepository;

    public AssignRoleHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task HandleAsync(AssignRoleCommand command, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(new TenantId(command.TenantId), cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        tenant.AssignRole(new UserId(command.UserId), command.Role);
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
