using FreeMediator;
using ManuFactor.Contracts.Profiles;

namespace ManuFactor.WebApp.Identity
{
    // Runs after GuestFallbackMiddleware. Only a real (non-Guest) Windows
    // identity gets a Profile row - trust model confirmed session 026: Guest
    // stays purely in-memory, no Data-port write on every anonymous visit.
    // Resolved Profile is stashed on HttpContext.Items for the rest of the
    // request/circuit to read.
    public class ProfileResolutionMiddleware(RequestDelegate next)
    {
        public const string HttpContextItemKey = "ManuFactor.CurrentProfile";

        public async Task InvokeAsync(HttpContext context, ISender mediator)
        {
            if (context.User.Identity is { IsAuthenticated: true } identity
                && identity.AuthenticationType != "Guest"
                && identity.Name is { Length: > 0 } windowsUsername)
            {
                var profile = await mediator.Send(new ResolveProfileCommand(windowsUsername));
                context.Items[HttpContextItemKey] = profile;
            }

            await next(context);
        }
    }

    public static class ProfileResolutionMiddlewareExtensions
    {
        public static IApplicationBuilder UseProfileResolution(this IApplicationBuilder app)
            => app.UseMiddleware<ProfileResolutionMiddleware>();
    }
}
