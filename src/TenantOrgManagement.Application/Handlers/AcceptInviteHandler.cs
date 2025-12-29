using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record AcceptInviteCommand(
    Guid TenantId,
    Guid InvitationId,
    Guid UserId);

public sealed class AcceptInviteHandler
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IClock _clock;

    public AcceptInviteHandler(ITenantRepository tenantRepository, IClock clock)
    {
        _tenantRepository = tenantRepository;
        _clock = clock;
    }

    public async Task HandleAsync(AcceptInviteCommand command, CancellationToken cancellationToken)
    {
        var tenantId = new TenantId(command.TenantId);
        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        tenant.AcceptInvite(new InvitationId(command.InvitationId), new UserId(command.UserId), _clock.UtcNow);
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
