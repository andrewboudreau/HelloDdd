using System;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Domain.Entities;

public sealed class Subscription
{
    private Subscription()
    {
    }

    public SubscriptionId Id { get; private set; }
    public string PlanId { get; private set; } = string.Empty;
    public SubscriptionStatus Status { get; private set; }
    public string ExternalReference { get; private set; } = string.Empty;
    public Slug Slug { get; private set; }
    public DateTimeOffset PeriodStart { get; private set; }
    public DateTimeOffset PeriodEnd { get; private set; }

    public static Subscription Create(
        SubscriptionId id,
        string planId,
        SubscriptionStatus status,
        string externalReference,
        Slug slug,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd)
    {
        return new Subscription
        {
            Id = id,
            PlanId = planId,
            Status = status,
            ExternalReference = externalReference,
            Slug = slug,
            PeriodStart = periodStart,
            PeriodEnd = periodEnd
        };
    }

    public void Update(
        string planId,
        SubscriptionStatus status,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd)
    {
        PlanId = planId;
        Status = status;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
    }
}
