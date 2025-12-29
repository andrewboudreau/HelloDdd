using System;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Domain.Entities;

public sealed class Invitation
{
    private Invitation()
    {
    }

    public Invitation(InvitationId id, string email, Role role, DateTimeOffset expiresAt)
    {
        Id = id;
        Email = email;
        Role = role;
        ExpiresAt = expiresAt;
        Status = InvitationStatus.Pending;
    }

    public InvitationId Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public Role Role { get; private set; }
    public InvitationStatus Status { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }

    public void Accept()
    {
        Status = InvitationStatus.Accepted;
    }

    public void Expire()
    {
        Status = InvitationStatus.Expired;
    }

    public void Revoke()
    {
        Status = InvitationStatus.Revoked;
    }
}
