using System.Net;
using CalendarManagement.Domain.Constants;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CalendarManagement.Tests.Api;

// Testar behörigheterna i docs/BEHORIGHETER.md.
// Behörigheten kontrolleras INNAN endpointen körs, så de här testerna
// behöver ingen databas – vid 401/403 når anropet aldrig koden som läser data.
public class AuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient(
        new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    // ---------- Employee försöker göra något som bara Admin får -> 403 ----------

    [Theory]
    [InlineData("POST", "/api/customers")]
    [InlineData("PUT", "/api/customers/1")]
    [InlineData("DELETE", "/api/customers/1")]
    [InlineData("POST", "/api/locations")]
    [InlineData("PUT", "/api/locations/1")]
    [InlineData("DELETE", "/api/locations/1")]
    [InlineData("POST", "/api/persons")]
    [InlineData("POST", "/api/persons/1/reset-password")]
    [InlineData("DELETE", "/api/activities/1/attachments/1")]
    public async Task Employee_OnAdminOnlyEndpoint_Returns403(string method, string url)
    {
        // Act
        var response = await SendAsync(method, url, Roles.Employee);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------- Konto utan någon av våra roller -> 403 överallt ----------

    [Theory]
    [InlineData("GET", "/api/customers")]
    [InlineData("GET", "/api/activities")]
    [InlineData("GET", "/api/persons")]
    [InlineData("POST", "/api/activities")]
    [InlineData("PUT", "/api/activities/1/information-fields/Hotell/hotelName")]
    public async Task UnknownRole_Returns403(string method, string url)
    {
        // Act
        var response = await SendAsync(method, url, role: "Guest");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------- Inte inloggad -> 401 ----------

    [Theory]
    [InlineData("GET", "/api/customers")]
    [InlineData("GET", "/api/activities")]
    [InlineData("POST", "/api/customers")]
    [InlineData("GET", "/api/auth/me")]
    public async Task NotLoggedIn_Returns401(string method, string url)
    {
        // Act
        var response = await SendAsync(method, url, role: null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // Skickar ett anrop med (eller utan) en låtsas-roll
    private Task<HttpResponseMessage> SendAsync(string method, string url, string? role)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);

        if (role is not null)
        {
            request.Headers.Add(TestAuthHandler.RoleHeader, role);
        }

        return _client.SendAsync(request);
    }
}
