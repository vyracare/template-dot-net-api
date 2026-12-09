using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using [assembly-generic].Common.Tenancy;
using Xunit;

namespace [assembly-generic].Tests.Tenancy;

public sealed class TenantContextTests
{
    [Fact]
    public void TenantIdRequiresAuthenticatedUser()
    {
        var context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("tenant_id", "tenant-a")]));
        var tenant = new HttpTenantContext(new HttpContextAccessor { HttpContext = context });
        Assert.Throws<InvalidOperationException>(() => tenant.TenantId);
    }

    [Fact]
    public async Task MissingMembershipIsForbidden()
    {
        var context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("tenant_id", "tenant-a")], "test"));
        var nextCalled = false;
        var middleware = new TenantContextMiddleware(_ => { nextCalled = true; return Task.CompletedTask; });
        await middleware.InvokeAsync(context);
        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task CompleteAuthenticatedClaimsAreAccepted()
    {
        var context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim("tenant_id", "tenant-a"), new Claim("membership_id", "member-a"),
            new Claim("tenant_role", "admin")], "test"));
        var nextCalled = false;
        await new TenantContextMiddleware(_ => { nextCalled = true; return Task.CompletedTask; }).InvokeAsync(context);
        Assert.True(nextCalled);
        Assert.Equal("tenant-a", new HttpTenantContext(new HttpContextAccessor { HttpContext = context }).TenantId);
    }
}
