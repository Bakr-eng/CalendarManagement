using System.Text.Json.Serialization;
using CalendarManagement.API;
using CalendarManagement.API.Endpoints;
using CalendarManagement.API.ErrorHandling;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Application.Services;
using CalendarManagement.Infrastructure.Data;
using CalendarManagement.Infrastructure.Identity;
using CalendarManagement.Infrastructure.Pdf;
using CalendarManagement.Infrastructure.Repositories;
using CalendarManagement.Infrastructure.Storage;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter())); // Det gör en enum till string i JSON istället för int

builder.Services.AddDbContext<CalendarDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Customers
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Persons (gäster och personal)
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IAccountService, AccountService>();

// Activities
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<IActivityService, ActivityService>();

// Locations
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationService, LocationService>();


// PDF Export
builder.Services.AddScoped<IPdfExportService, PdfExportService>();

// Attachments
builder.Services.AddScoped<IAttachmentRepository, AttachmentRepository>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddSingleton<IAttachmentStorage, LocalAttachmentStorage>();

// Information Fields
builder.Services.AddScoped<IInformationFieldRepository, InformationFieldRepository>();
builder.Services.AddScoped<IInformationFieldService, InformationFieldService>();

// Saved Information
builder.Services.AddScoped<ISavedInformationRepository, SavedInformationRepository>();
builder.Services.AddScoped<ISavedInformationService, SavedInformationService>();
// Customer Submissions
builder.Services.AddScoped<ICustomerSubmissionRepository, CustomerSubmissionRepository>();
builder.Services.AddScoped<ICustomerSubmissionService, CustomerSubmissionService>();

// Kundlänkar
builder.Services.AddScoped<ICustomerLinkRepository, CustomerLinkRepository>();
builder.Services.AddScoped<ICustomerLinkService, CustomerLinkService>();
builder.Services.AddScoped<IPublicCustomerLinkService, PublicCustomerLinkService>();
builder.Services.AddSingleton(TimeProvider.System);


var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins) // uttryckliga origins krävs för AllowCredentials
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()); // låter webbläsaren skicka inloggningscookien till ett annat origin
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

// Inloggning och roller
builder.Services.AddIdentityAuth();

// Begränsar antal inloggningsförsök per IP-adress
builder.Services.AddLoginRateLimiting();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<AppUser>>();

    const string email = "testkund@example.test";
    var password = app.Configuration["DevTestAccount:Password"];

    if (!string.IsNullOrWhiteSpace(password) &&
        await userManager.FindByEmailAsync(email) is null)
    {
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}


app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");
app.UseRateLimiter();    // 429 vid för många inloggningsförsök (efter CORS så att felet når frontend)
app.UseAuthentication(); // 1. vem är du? (läser cookien)
app.UseAuthorization();  // 2. får du göra det här? (kollar roller)
app.UseAntiforgery();    // 3. skydd för filuppladdning (efter inloggningen)

// ---------- Endpoints ----------
app.MapGet("/api/antiforgery/token",
    (HttpContext context, IAntiforgery antiforgery) =>
    {
        var tokens = antiforgery.GetAndStoreTokens(context);

        context.Response.Headers.CacheControl = "no-store";

        return Results.Ok(new
        {
            token = tokens.RequestToken
        });
    });


app.MapActivityEndpoints();
app.MapCustomerEndpoints();
app.MapLocationEndpoints();
app.MapPersonEndpoints();
app.MapInformationFieldEndpoints();
app.MapAttachmentEndpoints();
app.MapAuthEndpoints();
app.MapSavedInformationEndpoints();
app.MapCustomerSubmissionEndpoints();
app.MapCustomerLinkEndpoints();
app.MapPublicCustomerLinkEndpoints();


// ---------- Start ----------
// Skapa roller och första admin om de saknas
// I tester finns ingen databas – hoppa över att skapa roller och admin
if (!app.Environment.IsEnvironment("Testing"))
{
    await IdentitySeeder.SeedAsync(
        app.Services,
        builder.Configuration["AdminAccount:Email"],
        builder.Configuration["AdminAccount:Password"],
        builder.Configuration["AdminAccount:FullName"]);
}

app.Run();

// Gör Program synlig för testprojektet
public partial class Program;
