using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Abstractions;

public interface ILocationRepository
{
    Task<int> GetCountByTenantAsync(TenantId tenantId, CancellationToken cancellationToken);
    Task AddAsync(Location location, CancellationToken cancellationToken);
}
