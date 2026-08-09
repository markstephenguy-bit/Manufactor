using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;

namespace ManuFactor.WebApp.Identity
{
    // ADR-003 / trust model confirmed session 026: Windows Auth's answer is
    // trusted outright, every request, no re-verification. When it can't
    // resolve an identity, the caller becomes Guest instead of a 401 - never
    // a block page. This middleware is the sole authentication step for the
    // app; it does not rely on the framework's default challenge behavior.
    public class GuestFallbackMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GuestFallbackMiddleware> _logger;

        public GuestFallbackMiddleware(RequestDelegate next, ILogger<GuestFallbackMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var result = await context.AuthenticateAsync(NegotiateDefaults.AuthenticationScheme);

            if (result.Succeeded && result.Principal is not null)
            {
                context.User = result.Principal;
                _logger.LogInformation("Resolved Windows identity {Name}", result.Principal.Identity?.Name);
            }
            else
            {
                context.User = CreateGuestPrincipal();
                _logger.LogInformation("Windows identity not resolved - falling back to Guest");
            }

            await _next(context);
        }

        private static ClaimsPrincipal CreateGuestPrincipal()
        {
            var identity = new ClaimsIdentity(
                claims:
                [
                    new Claim(ClaimTypes.Name, "Guest"),
                    new Claim(ClaimTypes.Role, "Guest")
                ],
                authenticationType: "Guest");

            return new ClaimsPrincipal(identity);
        }
    }

    public static class GuestFallbackMiddlewareExtensions
    {
        public static IApplicationBuilder UseGuestFallback(this IApplicationBuilder app)
            => app.UseMiddleware<GuestFallbackMiddleware>();
    }
}
