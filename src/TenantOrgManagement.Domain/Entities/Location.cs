using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Domain.Entities;

public sealed class Location
{
    private Location()
    {
    }

    public Location(LocationId id, TenantId tenantId, string name, Slug slug)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Location name is required.");
        }

        Id = id;
        TenantId = tenantId;
        Name = name.Trim();
        Slug = slug;
    }

    public LocationId Id { get; private set; }
    public TenantId TenantId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Slug Slug { get; private set; }
}
