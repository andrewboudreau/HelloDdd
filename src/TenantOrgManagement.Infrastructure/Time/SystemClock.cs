using System;
using TenantOrgManagement.Application.Abstractions;

namespace TenantOrgManagement.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
