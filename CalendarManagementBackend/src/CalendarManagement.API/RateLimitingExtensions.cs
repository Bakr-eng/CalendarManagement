using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace CalendarManagement.API;

public static class RateLimitingExtensions
{
    // Namnet på policyn som används på /api/auth/login
    public const string LoginPolicy = "login";

    // Max antal inloggningsförsök per IP-adress och tidsfönster
    private const int LoginPermitLimit = 10;
    private static readonly TimeSpan LoginWindow = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddLoginRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // En egen "hink" per IP-adress: 10 försök per minut, sedan 429.
            // Lockout skyddar ett konto i taget – det här skyddar mot
            // att någon testar lösenord mot många olika konton.
            options.AddPolicy(LoginPolicy, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = LoginPermitLimit,
                        Window = LoginWindow,
                        QueueLimit = 0 // ställ inte anrop i kö, neka direkt
                    }));

            // Samma ProblemDetails-format som resten av API:t
            options.OnRejected = async (context, ct) =>
            {
                var response = context.HttpContext.Response;
                response.StatusCode = StatusCodes.Status429TooManyRequests;

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
                }

                await response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = "För många försök",
                    Detail = "För många inloggningsförsök. Vänta en minut och försök igen."
                }, ct);
            };
        });

        return services;
    }
}
