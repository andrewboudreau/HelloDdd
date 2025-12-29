using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Domain.Entities;

public sealed class Membership
{
    private Membership()
    {
    }

    public Membership(UserId userId, Role role, MembershipStatus status)
    {
        UserId = userId;
        Role = role;
        Status = status;
    }

    public UserId UserId { get; private set; }
    public Role Role { get; private set; }
    public MembershipStatus Status { get; private set; }

    public void AssignRole(Role role) => Role = role;

    public void Disable() => Status = MembershipStatus.Disabled;
}
