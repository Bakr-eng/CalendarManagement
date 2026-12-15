using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalendarManagement.API.Endpoints;

public static class PublicCustomerLinkEndpoints
{
    public static IEndpointRouteBuilder MapPublicCustomerLinkEndpoints(this IEndpointRouteBuilder app)
    {
        // Öppna endpoints för kunden – ingen inloggning.
        // Skyddet är token i adressen: 64 slumpade tecken som bara kunden har fått.
        var group = app.MapGroup("/api/public/customer-link/{token}")
            .WithTags("PublicCustomerLink")
            .AllowAnonymous();

        // GET – aktivitetens grundinfo och kundens anteckningar
        group.MapGet("/", async (string token, IPublicCustomerLinkService service, CancellationToken ct) =>
        {
            var activity = await service.GetAsync(token, ct);
            return activity is null ? Results.NotFound() : Results.Ok(activity);
        });

        // PUT – spara kundens anteckningar (ersätter den gamla texten)
        group.MapPut("/notes", async (
            string token,
            SaveCustomerNotesRequest request,
            IPublicCustomerLinkService service,
            CancellationToken ct) =>
        {
            var saved = await service.SaveNotesAsync(token, request, ct);
            return saved ? Results.NoContent() : Results.NotFound();
        });

        group.MapGet("/submissions", async (string token, IPublicCustomerLinkService service, CancellationToken ct) =>
        {
            var form = await service.GetSubmissionFormAsync(token, ct);
            return form is null ? Results.NotFound() : Results.Ok(form);
        });

        group.MapPost("/submissions", async (
            string token,
            SubmitSectionRequest request,
            IPublicCustomerLinkService service,
            CancellationToken ct) =>
        {
            var created = await service.SubmitSectionAsync(token, request, ct);
            return created is null ? Results.NotFound() : Results.Ok(created);
        });

        // POST – ladda upp en bild
        group.MapPost("/images", async (
            string token,
            IFormFile file,
            IPublicCustomerLinkService service,
            CancellationToken ct) =>
        {
            await using var stream = file.OpenReadStream();

            var created = await service.UploadImageAsync(token, file.FileName, file.Length, stream, ct);
            return created is null ? Results.NotFound() : Results.Ok(created);
        })
        // Kunden är inte inloggad (ingen cookie) – då behövs inte CSRF-skyddet
        .DisableAntiforgery()
        .WithMetadata(
            new RequestSizeLimitAttribute(11L * 1024 * 1024),
            new RequestFormLimitsAttribute { MultipartBodyLengthLimit = 11L * 1024 * 1024 });

        return app;
    }
}
