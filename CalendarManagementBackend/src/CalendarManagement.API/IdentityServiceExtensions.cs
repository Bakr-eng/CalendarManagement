using CalendarManagement.Domain.Constants;
using CalendarManagement.Infrastructure.Data;
using CalendarManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace CalendarManagement.API;

public static class IdentityServiceExtensions
{
    public static IServiceCollection AddIdentityAuth(this IServiceCollection services)
    {
        services
            .AddIdentityCore<AppUser>(options =>
            {
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Lås kontot i 15 min efter 5 felaktiga lösenord (skydd mot gissning)
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;

                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<CalendarDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services
            .AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "CalendarManagement.Auth";
            options.Cookie.HttpOnly = true;                 // JavaScript kan inte läsa cookien
            options.Cookie.SameSite = SameSiteMode.Strict;  // skickas inte från andra webbplatser
            options.ExpireTimeSpan = TimeSpan.FromHours(8); // en arbetsdag ska inte behöva logga in igen för varje request
            options.SlidingExpiration = true;               // förlängs så länge man är aktiv

            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized; // inte inloggad
                return Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden; // fel roll
                return Task.CompletedTask;
            };
        });

        services.AddAuthorization(options =>
        {
            // Alla endpoints kräver inloggning, om inget annat sägs
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            // Namngivna regler – används med .RequireAuthorization(Policies.X)
            options.AddPolicy(Policies.Staff, policy => policy.RequireRole(Policies.StaffRoles));
            options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(Roles.Admin));
        });

        return services;
    }
}
