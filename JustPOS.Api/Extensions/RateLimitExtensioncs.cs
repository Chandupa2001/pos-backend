using System.Security.Claims;
using System.Threading.RateLimiting;
using JustPOS.Api.Common;
using Microsoft.AspNetCore.RateLimiting;

namespace JustPOS.Api.Extensions
{
    public static class RateLimitExtension
    {
        public static IServiceCollection AddRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                // Applies to every request: per user when logged in, otherwise per IP address
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    FixedWindow(UserId(context) ?? IpAddress(context), permitLimit: 100, TimeSpan.FromMinutes(1)));

                // Slows down password guessing at login
                options.AddPolicy(RateLimitPolicies.Login, context =>
                    FixedWindow(IpAddress(context), permitLimit: 10, TimeSpan.FromMinutes(15)));

                // Slows down guessing of the old password with a stolen session
                options.AddPolicy(RateLimitPolicies.ChangePassword, context =>
                    FixedWindow(UserId(context) ?? IpAddress(context), permitLimit: 5, TimeSpan.FromMinutes(15)));

                // Slows down guessing of the setup key
                options.AddPolicy(RateLimitPolicies.Setup, context =>
                    FixedWindow(IpAddress(context), permitLimit: 5, TimeSpan.FromMinutes(15)));

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, cancellationToken) =>
                {
                    // Tells the client how many seconds to wait
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    {
                        context.HttpContext.Response.Headers.RetryAfter =
                            ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                    }

                    await context.HttpContext.Response.WriteAsJsonAsync(
                        new ApiResponse(false, "Too many requests. Please try again later"),
                        cancellationToken);
                };
            });

            return services;
        }

        private static RateLimitPartition<string> FixedWindow(string key, int permitLimit, TimeSpan window)
        {
            return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0
            });
        }

        private static string? UserId(HttpContext context) =>
            context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        private static string IpAddress(HttpContext context) =>
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}