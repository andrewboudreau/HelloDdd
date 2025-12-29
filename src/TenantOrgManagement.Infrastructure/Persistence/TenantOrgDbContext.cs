using Microsoft.EntityFrameworkCore;
using TenantOrgManagement.Domain.Entities;

namespace TenantOrgManagement.Infrastructure.Persistence;

public sealed class TenantOrgDbContext : DbContext
{
    public TenantOrgDbContext(DbContextOptions<TenantOrgDbContext> options) : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Location> Locations => Set<Location>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(builder =>
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasConversion(id => id.Value, value => new(value));
            builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Slug).HasConversion(s => s.Value, value => new(value)).HasMaxLength(64);

            builder.OwnsOne(t => t.Subscription, subscription =>
            {
                subscription.Property(s => s.Id).HasConversion(id => id.Value, value => new(value));
                subscription.Property(s => s.PlanId).IsRequired().HasMaxLength(50);
                subscription.Property(s => s.ExternalReference).HasMaxLength(200);
                subscription.Property(s => s.Slug).HasConversion(s => s.Value, value => new(value)).HasMaxLength(64);
            });

            builder.Property(t => t.Entitlements.MaxSchedules).HasColumnName("Entitlements_MaxSchedules");
            builder.Property(t => t.Entitlements.MaxUsers).HasColumnName("Entitlements_MaxUsers");
            builder.Property(t => t.Entitlements.ReportingEnabled).HasColumnName("Entitlements_ReportingEnabled");

            builder.OwnsMany(t => t.Memberships, membership =>
            {
                membership.WithOwner().HasForeignKey("TenantId");
                membership.Property(m => m.UserId).HasConversion(id => id.Value, value => new(value));
                membership.HasKey("TenantId", "UserId");
            });
            builder.Navigation(t => t.Memberships).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.OwnsMany(t => t.Invitations, invitation =>
            {
                invitation.WithOwner().HasForeignKey("TenantId");
                invitation.Property(i => i.Id).HasConversion(id => id.Value, value => new(value));
                invitation.Property(i => i.Email).IsRequired().HasMaxLength(200);
                invitation.HasKey("TenantId", "Id");
            });
            builder.Navigation(t => t.Invitations).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Location>(builder =>
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Id).HasConversion(id => id.Value, value => new(value));
            builder.Property(l => l.TenantId).HasConversion(id => id.Value, value => new(value));
            builder.Property(l => l.Name).IsRequired().HasMaxLength(200);
            builder.Property(l => l.Slug).HasConversion(s => s.Value, value => new(value)).HasMaxLength(64);
        });
    }
}
