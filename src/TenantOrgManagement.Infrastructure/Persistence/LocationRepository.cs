using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Infrastructure.Persistence;

public sealed class LocationRepository : ILocationRepository
{
    private readonly TenantOrgDbContext _dbContext;

    public LocationRepository(TenantOrgDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> GetCountByTenantAsync(TenantId tenantId, CancellationToken cancellationToken)
    {
        return _dbContext.Locations.CountAsync(l => l.TenantId == tenantId, cancellationToken);
    }

    public async Task AddAsync(Location location, CancellationToken cancellationToken)
    {
        await _dbContext.Locations.AddAsync(location, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
