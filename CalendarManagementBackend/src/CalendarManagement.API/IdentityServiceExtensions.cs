using CalendarManagement.Infrastructure.Data;
using CalendarManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace CalendarManagement.API;

public static class IdentityServiceExtensions
{
    // "this IServiceCollection" gör att metoden kan anropas som builder.Services.AddIdentityAuth()
    public static IServiceCollection AddIdentityAuth(this IServiceCollection services)
    {
        services
            .AddIdentityCore<AppUser>(options =>
            {
                // Lösenordsregler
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
            .AddSignInManager();                           

        services
            .AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "CalendarManagement.Auth";
            options.Cookie.HttpOnly = true;                 // JavaScript kan inte läsa cookien
            options.Cookie.SameSite = SameSiteMode.Strict;  // skickas inte från andra webbplatser
            options.ExpireTimeSpan = TimeSpan.FromHours(8); // en arbetsdag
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

        // Alla endpoints kräver inloggning, om inget annat sägs
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}