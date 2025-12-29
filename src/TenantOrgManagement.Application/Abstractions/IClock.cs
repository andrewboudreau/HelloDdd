using System;

namespace TenantOrgManagement.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
