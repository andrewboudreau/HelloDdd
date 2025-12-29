using System;
using System.Text.RegularExpressions;
using TenantOrgManagement.Domain.Abstractions;

namespace TenantOrgManagement.Domain.ValueObjects;

public readonly record struct Slug(string Value)
{
    private static readonly Regex Allowed = new("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled);

    public static Slug Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Slug is required.");
        }

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length < 3 || normalized.Length > 64)
        {
            throw new DomainException("Slug must be between 3 and 64 characters.");
        }

        if (!Allowed.IsMatch(normalized))
        {
            throw new DomainException("Slug must contain only lowercase letters, numbers, and hyphens.");
        }

        return new Slug(normalized);
    }

    public override string ToString() => Value;
}
