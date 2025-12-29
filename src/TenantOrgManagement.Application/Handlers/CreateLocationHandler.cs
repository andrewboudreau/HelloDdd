using System;
using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Handlers;

public sealed record CreateLocationCommand(
    Guid TenantId,
    string Name,
    string Slug);

public sealed class CreateLocationHandler
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ILocationRepository _locationRepository;

    public CreateLocationHandler(ITenantRepository tenantRepository, ILocationRepository locationRepository)
    {
        _tenantRepository = tenantRepository;
        _locationRepository = locationRepository;
    }

    public async Task<LocationId> HandleAsync(CreateLocationCommand command, CancellationToken cancellationToken)
    {
        var tenantId = new TenantId(command.TenantId);
        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            throw new DomainException("Tenant not found.");
        }

        var existingCount = await _locationRepository.GetCountByTenantAsync(tenantId, cancellationToken);
        if (existingCount >= tenant.Entitlements.MaxSchedules)
        {
            throw new DomainException("Schedule limit reached for this subscription.");
        }

        var locationId = LocationId.New();
        var slug = Slug.Create(command.Slug);
        var location = new Location(locationId, tenantId, command.Name, slug);

        await _locationRepository.AddAsync(location, cancellationToken);
        return locationId;
    }
}
