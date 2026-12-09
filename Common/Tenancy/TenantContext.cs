using System.Security.Claims;

namespace [assembly-generic].Common.Tenancy;

public interface ITenantContext
{
    string TenantId { get; }
}

public sealed class HttpTenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    public string TenantId
    {
        get
        {
            var user = accessor.HttpContext?.User;
            var id = user?.Identity?.IsAuthenticated == true ? user.FindFirstValue("tenant_id") : null;
            return !string.IsNullOrWhiteSpace(id)
                ? id
                : throw new InvalidOperationException("Authenticated tenant context is required.");
        }
    }
}

public sealed class TenantContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true &&
            (string.IsNullOrWhiteSpace(context.User.FindFirstValue("tenant_id")) ||
             string.IsNullOrWhiteSpace(context.User.FindFirstValue("membership_id")) ||
             string.IsNullOrWhiteSpace(context.User.FindFirstValue("tenant_role"))))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        await next(context);
    }
}
