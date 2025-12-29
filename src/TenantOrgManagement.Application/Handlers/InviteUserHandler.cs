using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record InviteUserCommand(
    Guid TenantId,
    string Email,
    Role Role,
    TimeSpan TimeToLive);

public sealed class InviteUserHandler
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IClock _clock;

    public InviteUserHandler(ITenantRepository tenantRepository, IClock clock)
    {
        _tenantRepository = tenantRepository;
        _clock = clock;
    }

    public async Task<InvitationId> HandleAsync(InviteUserCommand command, CancellationToken cancellationToken)
    {
        var tenantId = new TenantId(command.TenantId);
        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        var invitationId = InvitationId.New();
        tenant.InviteUser(invitationId, command.Email, command.Role, _clock.UtcNow, command.TimeToLive);

        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
        return invitationId;
    }
}
