using System.Security.Claims;
using JustPOS.Application.Common;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace JustPOS.Api.Extensions
{
    public static class SessionAuthenticationExtension
    {
        public static IServiceCollection AddSessionAuthentication(
            this IServiceCollection services,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            services.Configure<SessionSettings>(configuration.GetSection(SessionSettings.SectionName));

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "justpos.session";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                    options.Cookie.SecurePolicy = environment.IsDevelopment()
                        ? CookieSecurePolicy.SameAsRequest
                        : CookieSecurePolicy.Always;

                    // The end time is set at login and is never extended
                    options.SlidingExpiration = false;

                    options.Events = new CookieAuthenticationEvents
                    {
                        // An API answers with a status code instead of redirecting to a login page
                        OnRedirectToLogin = context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return Task.CompletedTask;
                        },
                        OnRedirectToAccessDenied = context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            return Task.CompletedTask;
                        },

                        // Runs on every request: the session must still exist on the server
                        OnValidatePrincipal = ValidateSessionAsync
                    };
                });

            return services;
        }

        private static async Task ValidateSessionAsync(CookieValidatePrincipalContext context)
        {
            var provider = context.HttpContext.RequestServices;
            var sessions = provider.GetRequiredService<IUserSessionRepository>();
            var users = provider.GetRequiredService<IUserRepository>();

            var sessionId = context.Principal?.FindFirstValue(ClaimTypes.Sid);
            var session = Guid.TryParse(sessionId, out var id) ? await sessions.GetByIdAsync(id) : null;

            var user = session is not null && session.ExpiresAt > DateTime.UtcNow
                ? await users.GetByIdAsync(session.UserId)
                : null;

            // Deactivated users and old roles are rejected too
            if (user is null || !user.IsActive || !context.Principal!.IsInRole(user.Role.ToString()))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }
    }
}