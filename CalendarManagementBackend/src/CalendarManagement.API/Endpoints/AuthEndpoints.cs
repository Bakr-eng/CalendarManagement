using System.Security.Claims;
using CalendarManagement.Application.DTOs;
using CalendarManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace CalendarManagement.API.Endpoints;

public static class AuthEndpoints
{
    private const string WrongCredentials = "Fel e-post eller lösenord.";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Auth");

        group.MapPost("/login", async (
            LoginRequest request,
            SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.Problem(WrongCredentials, statusCode: StatusCodes.Status401Unauthorized);
            }

            var user = await userManager.FindByEmailAsync(request.Email.Trim());
            if (user is null)
            {
                return Results.Problem(WrongCredentials, statusCode: StatusCodes.Status401Unauthorized);
            }

            var result = await signInManager.PasswordSignInAsync(
                user, request.Password, isPersistent: false, lockoutOnFailure: true); // isPersistent är false eftersom vi inte vill att cookien ska sparas när webbläsaren stängs

            if (result.IsLockedOut)
            {
                return Results.Problem(
                    "För många felaktiga försök. Kontot är låst i 15 minuter.",
                    statusCode: StatusCodes.Status401Unauthorized);
            }

            if (!result.Succeeded)
            {
                return Results.Problem(WrongCredentials, statusCode: StatusCodes.Status401Unauthorized);
            }

            return Results.Ok(await ToDtoAsync(user, userManager));
        })
        .AllowAnonymous() // man måste kunna logga in utan att vara inloggad
        .RequireRateLimiting(RateLimitingExtensions.LoginPolicy); // max 10 försök per minut och IP

        group.MapPost("/logout", async (SignInManager<AppUser> signInManager) =>
        {
            // Tar bort cookien
            await signInManager.SignOutAsync();
            return Results.NoContent();
        })
        .RequireAuthorization(); // bara inloggade

        group.MapGet("/me", async (ClaimsPrincipal principal, UserManager<AppUser> userManager) =>
        {
            var user = await userManager.GetUserAsync(principal);

            return user is null
                ? Results.Unauthorized()
                : Results.Ok(await ToDtoAsync(user, userManager));
        })
        .RequireAuthorization();

        return app;
    }

    private static async Task<CurrentUserDto> ToDtoAsync(AppUser user, UserManager<AppUser> userManager)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new CurrentUserDto(user.Id, user.Email ?? "", user.FullName, roles);
    }
}
