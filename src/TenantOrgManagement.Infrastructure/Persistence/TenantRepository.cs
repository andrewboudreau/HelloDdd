using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Domain.Entities;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Infrastructure.Persistence;

public sealed class TenantRepository : ITenantRepository
{
    private readonly TenantOrgDbContext _dbContext;

    public TenantRepository(TenantOrgDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Tenant?> GetByIdAsync(TenantId id, CancellationToken cancellationToken)
    {
        return _dbContext.Tenants
            .Include(t => t.Memberships)
            .Include(t => t.Invitations)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        await _dbContext.Tenants.AddAsync(tenant, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        _dbContext.Tenants.Update(tenant);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
