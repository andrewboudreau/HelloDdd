using System;
using System.Collections.Generic;
using System.Linq;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Domain.ValueObjects;

namespace TenantOrgManagement.Domain.Entities;

public sealed class Tenant
{
    private readonly List<Membership> _memberships = new();
    private readonly List<Invitation> _invitations = new();

    private Tenant()
    {
    }

    private Tenant(TenantId id, string name, Slug slug, Subscription subscription, Entitlements entitlements)
    {
        Id = id;
        Name = name;
        Slug = slug;
        Subscription = subscription;
        Entitlements = entitlements;
    }

    public TenantId Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Slug Slug { get; private set; }
    public Subscription Subscription { get; private set; } = default!;
    public Entitlements Entitlements { get; private set; }
    public IReadOnlyCollection<Membership> Memberships => _memberships.AsReadOnly();
    public IReadOnlyCollection<Invitation> Invitations => _invitations.AsReadOnly();

    public static Tenant Create(
        TenantId id,
        string name,
        Slug slug,
        Subscription subscription,
        Entitlements entitlements,
        UserId ownerUserId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Tenant name is required.");
        }

        var tenant = new Tenant(id, name.Trim(), slug, subscription, entitlements);
        tenant.AddMembership(ownerUserId, Role.TenantOwner);
        return tenant;
    }

    public void AddMembership(UserId userId, Role role)
    {
        if (_memberships.Any(m => m.UserId == userId))
        {
            throw new DomainException("User already has a membership.");
        }

        EnsureUnderUserLimit();
        _memberships.Add(new Membership(userId, role, MembershipStatus.Active));
    }

    public Invitation InviteUser(InvitationId invitationId, string email, Role role, DateTimeOffset now, TimeSpan ttl)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Email is required.");
        }

        EnsureUnderUserLimit();
        var invitation = new Invitation(invitationId, email.Trim(), role, now.Add(ttl));
        _invitations.Add(invitation);
        return invitation;
    }

    public Membership AcceptInvite(InvitationId invitationId, UserId userId, DateTimeOffset now)
    {
        var invitation = _invitations.FirstOrDefault(i => i.Id == invitationId);
        if (invitation is null)
        {
            throw new DomainException("Invitation not found.");
        }

        if (invitation.Status != InvitationStatus.Pending)
        {
            throw new DomainException("Invitation is not active.");
        }

        if (invitation.ExpiresAt <= now)
        {
            invitation.Expire();
            throw new DomainException("Invitation expired.");
        }

        EnsureUnderUserLimit();
        var membership = new Membership(userId, invitation.Role, MembershipStatus.Active);
        _memberships.Add(membership);
        invitation.Accept();
        return membership;
    }

    public void AssignRole(UserId userId, Role role)
    {
        var membership = _memberships.FirstOrDefault(m => m.UserId == userId);
        if (membership is null)
        {
            throw new DomainException("Membership not found.");
        }

        if (membership.Role == Role.TenantOwner && role != Role.TenantOwner)
        {
            EnsureAnotherOwnerExists(userId);
        }

        membership.AssignRole(role);
    }

    public void DisableMembership(UserId userId)
    {
        var membership = _memberships.FirstOrDefault(m => m.UserId == userId);
        if (membership is null)
        {
            throw new DomainException("Membership not found.");
        }

        if (membership.Role == Role.TenantOwner)
        {
            EnsureAnotherOwnerExists(userId);
        }

        membership.Disable();
    }

    public void RemoveMembership(UserId userId)
    {
        var membership = _memberships.FirstOrDefault(m => m.UserId == userId);
        if (membership is null)
        {
            throw new DomainException("Membership not found.");
        }

        if (membership.Role == Role.TenantOwner)
        {
            EnsureAnotherOwnerExists(userId);
        }

        _memberships.Remove(membership);
    }

    public void UpdateEntitlements(Entitlements entitlements)
    {
        Entitlements = entitlements;
    }

    public void UpdateSubscription(string planId, SubscriptionStatus status, DateTimeOffset start, DateTimeOffset end)
    {
        Subscription.Update(planId, status, start, end);
        Entitlements = Entitlements.ForPlan(planId);
    }

    private void EnsureUnderUserLimit()
    {
        var activeCount = _memberships.Count(m => m.Status == MembershipStatus.Active);
        if (activeCount >= Entitlements.MaxUsers)
        {
            throw new DomainException("User limit reached for this subscription.");
        }
    }

    private void EnsureAnotherOwnerExists(UserId userId)
    {
        var ownerCount = _memberships.Count(m => m.Role == Role.TenantOwner && m.UserId != userId);
        if (ownerCount == 0)
        {
            throw new DomainException("Tenant must have at least one owner.");
        }
    }
}
