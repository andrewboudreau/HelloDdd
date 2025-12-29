namespace TenantOrgManagement.Domain.Entities;

public readonly record struct Entitlements(int MaxSchedules, int MaxUsers, bool ReportingEnabled)
{
    public static Entitlements FreeTier() => new(MaxSchedules: 1, MaxUsers: 5, ReportingEnabled: false);
    public static Entitlements ProTier() => new(MaxSchedules: 10, MaxUsers: 50, ReportingEnabled: true);
    public static Entitlements EnterpriseTier() => new(MaxSchedules: 100, MaxUsers: 1000, ReportingEnabled: true);

    public static Entitlements ForPlan(string planId)
    {
        return planId switch
        {
            "free" => FreeTier(),
            "pro" => ProTier(),
            "enterprise" => EnterpriseTier(),
            _ => FreeTier()
        };
    }
}
