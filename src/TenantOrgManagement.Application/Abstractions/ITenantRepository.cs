using System.Threading;
using System.Threading.Tasks;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Application.Abstractions;

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(TenantId id, CancellationToken cancellationToken);
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
    Task UpdateAsync(Tenant tenant, CancellationToken cancellationToken);
}
