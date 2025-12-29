using Microsoft.EntityFrameworkCore;

using TenantOrgManagement.Application.Abstractions;
using TenantOrgManagement.Application.Handlers;
using TenantOrgManagement.Domain.Abstractions;
using TenantOrgManagement.Domain.Enums;
using TenantOrgManagement.Infrastructure.Persistence;
using TenantOrgManagement.Infrastructure.Time;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<TenantOrgDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<IClock, SystemClock>();

builder.Services.AddScoped<CreateSubscriptionHandler>();
builder.Services.AddScoped<CreateLocationHandler>();
builder.Services.AddScoped<InviteUserHandler>();
builder.Services.AddScoped<AddMembershipHandler>();
builder.Services.AddScoped<AcceptInviteHandler>();
builder.Services.AddScoped<AssignRoleHandler>();
builder.Services.AddScoped<DisableUserHandler>();
builder.Services.AddScoped<RemoveMembershipHandler>();
builder.Services.AddScoped<UpdateSubscriptionHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TenantOrgDbContext>();
    await db.Database.EnsureCreatedAsync();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/tenants", async (
    CreateSubscriptionRequest request,
    CreateSubscriptionHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var command = new CreateSubscriptionCommand(
            request.TenantName,
            request.SubscriptionSlug,
            request.OwnerUserId,
            request.PlanId,
            request.ExternalReference ?? string.Empty,
            request.Status,
            request.PeriodStart,
            request.PeriodEnd);

        var tenantId = await handler.HandleAsync(command, cancellationToken);
        return Results.Created($"/tenants/{tenantId.Value}", new { tenantId = tenantId.Value });
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/locations", async (
    Guid tenantId,
    CreateLocationRequest request,
    CreateLocationHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var command = new CreateLocationCommand(tenantId, request.Name, request.Slug);
        var locationId = await handler.HandleAsync(command, cancellationToken);
        return Results.Created($"/tenants/{tenantId}/locations/{locationId.Value}", new { locationId = locationId.Value });
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/invitations", async (
    Guid tenantId,
    InviteUserRequest request,
    InviteUserHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var ttl = request.TimeToLive ?? TimeSpan.FromDays(7);
        var command = new InviteUserCommand(tenantId, request.Email, request.Role, ttl);
        var invitationId = await handler.HandleAsync(command, cancellationToken);
        return Results.Ok(new { invitationId = invitationId.Value });
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/memberships", async (
    Guid tenantId,
    AddMembershipRequest request,
    AddMembershipHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var command = new AddMembershipCommand(tenantId, request.UserId, request.Role);
        await handler.HandleAsync(command, cancellationToken);
        return Results.Ok();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/invitations/{invitationId:guid}/accept", async (
    Guid tenantId,
    Guid invitationId,
    AcceptInviteRequest request,
    AcceptInviteHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var command = new AcceptInviteCommand(tenantId, invitationId, request.UserId);
        await handler.HandleAsync(command, cancellationToken);
        return Results.Ok();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/memberships/{userId:guid}/role", async (
    Guid tenantId,
    Guid userId,
    AssignRoleRequest request,
    AssignRoleHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var command = new AssignRoleCommand(tenantId, userId, request.Role);
        await handler.HandleAsync(command, cancellationToken);
        return Results.Ok();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/memberships/{userId:guid}/disable", async (
    Guid tenantId,
    Guid userId,
    DisableUserHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        await handler.HandleAsync(new DisableUserCommand(tenantId, userId), cancellationToken);
        return Results.Ok();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapDelete("/tenants/{tenantId:guid}/memberships/{userId:guid}", async (
    Guid tenantId,
    Guid userId,
    RemoveMembershipHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        await handler.HandleAsync(new RemoveMembershipCommand(tenantId, userId), cancellationToken);
        return Results.Ok();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/tenants/{tenantId:guid}/subscription", async (
    Guid tenantId,
    UpdateSubscriptionRequest request,
    UpdateSubscriptionHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var command = new UpdateSubscriptionCommand(
            tenantId,
            request.PlanId,
            request.Status,
            request.PeriodStart,
            request.PeriodEnd);
        await handler.HandleAsync(command, cancellationToken);
        return Results.Ok();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

sealed record CreateSubscriptionRequest(
    string TenantName,
    string SubscriptionSlug,
    Guid OwnerUserId,
    string PlanId,
    SubscriptionStatus Status,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd,
    string? ExternalReference);

sealed record CreateLocationRequest(string Name, string Slug);

sealed record InviteUserRequest(string Email, Role Role, TimeSpan? TimeToLive);

sealed record AddMembershipRequest(Guid UserId, Role Role);

sealed record AcceptInviteRequest(Guid UserId);

sealed record AssignRoleRequest(Role Role);

sealed record UpdateSubscriptionRequest(
    string PlanId,
    SubscriptionStatus Status,
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd);
