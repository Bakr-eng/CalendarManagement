using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.API.Endpoints;

public static class PersonEndpoints
{
    public static IEndpointRouteBuilder MapPersonEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/persons")
            .WithTags("Persons");

        // GET /api/persons
        group.MapGet("/", async (IPersonRepository repository) =>
        {
            var persons = await repository.GetAllAsync();

            return Results.Ok(persons.Select(person => new
            {
                person.Id,
                person.Name
            }));
        });

        // POST /api/persons
        group.MapPost("/", async (CreatePersonRequest request, IPersonRepository repository) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Name is required.");
            }

            var person = new Person
            {
                Name = request.Name.Trim()
            };

            var createdPerson = await repository.AddAsync(person);

            return Results.Json(
                new { createdPerson.Id, createdPerson.Name },
                statusCode: StatusCodes.Status201Created
            );
        });

        return app;
    }
}

public record CreatePersonRequest(string Name);