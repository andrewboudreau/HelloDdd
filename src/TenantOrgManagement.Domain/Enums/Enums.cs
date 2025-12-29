namespace TenantOrgManagement.Domain.Enums;

public enum Role
{
    TenantOwner = 0,
    TenantAdmin = 1,
    Scheduler = 2,
    Member = 3
}

public enum MembershipStatus
{
    Active = 0,
    Disabled = 1
}

public enum InvitationStatus
{
    Pending = 0,
    Accepted = 1,
    Expired = 2,
    Revoked = 3
}

public enum SubscriptionStatus
{
    Trialing = 0,
    Active = 1,
    PastDue = 2,
    Canceled = 3
}
