using CalendarManagement.Application.DTOs;
using CalendarManagement.Application.Exceptions;
using CalendarManagement.Application.Interfaces;
using CalendarManagement.Domain.Constants;
using CalendarManagement.Domain.Entities;

namespace CalendarManagement.Application.Services;

public class PersonService(IPersonRepository repository, IAccountService accounts) : IPersonService
{
    public const int NameMaxLength = 200;

    public async Task<List<PersonDto>> GetAllAsync(CancellationToken ct = default)
    {
        var persons = await repository.GetAllAsync(ct);

        // Hämta e-post och roll för all personal på en gång (inte en fråga per person)
        var staffIds = persons.Where(p => p.AppUserId is not null).Select(p => p.AppUserId!);
        var staffAccounts = await accounts.GetManyAsync(staffIds, ct);

        return persons.Select(p => ToDto(p, staffAccounts)).ToList();
    }

    public async Task<PersonDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var person = await repository.GetByIdAsync(id, ct);
        if (person is null)
        {
            return null;
        }

        var staffAccounts = person.AppUserId is null
            ? []
            : await accounts.GetManyAsync([person.AppUserId], ct);

        return ToDto(person, staffAccounts);
    }

    public async Task<PersonDto> CreateAsync(CreatePersonRequest request, CancellationToken ct = default)
    {
        Validate(request);

        var name = request.Name.Trim();
        string? appUserId = null;

        // 1. Personal: skapa kontot först
        if (request.IsStaff)
        {
            var account = await accounts.CreateAsync(
                request.Email!.Trim(), name, request.Role!, request.Password!, ct);

            // T.ex. för kort lösenord eller e-posten finns redan -> 400 med felen
            if (!account.Succeeded)
            {
                throw new RequestValidationException(account.Errors);
            }

            appUserId = account.AppUserId;
        }

        // 2. Spara personen
        var person = new Person { Name = name, AppUserId = appUserId };

        try
        {
            await repository.AddAsync(person, ct);
        }
        catch
        {
            // "Allt eller inget": gick det inte att spara personen, ta bort kontot igen
            if (appUserId is not null)
            {
                await accounts.DeleteAsync(appUserId, CancellationToken.None);
            }
            throw;
        }

        var staffAccounts = appUserId is null
            ? []
            : await accounts.GetManyAsync([appUserId], ct);

        return ToDto(person, staffAccounts);
    }

    public async Task<ResetPasswordResult?> ResetPasswordAsync(int personId, CancellationToken ct = default)
    {
        var person = await repository.GetByIdAsync(personId, ct);

        // Finns inte, eller är en gäst (har inget konto) -> 404
        if (person?.AppUserId is null)
        {
            return null;
        }

        var newPassword = await accounts.ResetPasswordAsync(person.AppUserId, ct);
        return newPassword is null ? null : new ResetPasswordResult(newPassword);
    }

    public async Task<PersonDto?> UpdateAsync(int id, UpdatePersonRequest request, CancellationToken ct = default)
    {
        var person = await repository.GetByIdAsync(id, ct);
        if (person is null)
        {
            return null; // 404
        }

        ValidateUpdate(request, person.IsStaff);

        var name = request.Name.Trim();

        // 1. Personal: uppdatera kontot först. Används e-posten redan -> 400, inget sparas.
        if (person.AppUserId is not null)
        {
            var errors = await accounts.UpdateAsync(person.AppUserId, request.Email!.Trim(), name, ct);
            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }
        }

        // 2. Spara namnet på personen
        person.Name = name;
        await repository.UpdateAsync(person, ct);

        var staffAccounts = person.AppUserId is null
            ? []
            : await accounts.GetManyAsync([person.AppUserId], ct);

        return ToDto(person, staffAccounts);
    }

    public async Task<bool> DeleteAsync(int id, string? currentUserId, CancellationToken ct = default)
    {
        var person = await repository.GetByIdAsync(id, ct);
        if (person is null)
        {
            return false; // 404
        }

        // Admin får inte ta bort sig själv – då kan ingen logga in som admin längre
        if (person.AppUserId is not null && person.AppUserId == currentUserId)
        {
            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                ["person"] = ["Du kan inte ta bort ditt eget konto."]
            });
        }

        // 1. Ta bort kontot först, så att personen inte kan logga in längre.
        //    Skulle steg 2 misslyckas blir personen bara en gäst (inget konto kvar).
        if (person.AppUserId is not null)
        {
            await accounts.DeleteAsync(person.AppUserId, ct);
        }

        // 2. Ta bort personen (aktiviteterna blir "saknar ansvarig")
        return await repository.DeleteAsync(id, ct);
    }

    private static void ValidateUpdate(UpdatePersonRequest request, bool isStaff)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors["name"] = ["Namn måste fyllas i."];
        }
        else if (request.Name.Trim().Length > NameMaxLength)
        {
            errors["name"] = [$"Namn får vara högst {NameMaxLength} tecken."];
        }

        // Bara personal har e-post (gästens e-post ignoreras)
        if (isStaff && string.IsNullOrWhiteSpace(request.Email))
        {
            errors["email"] = ["E-post måste fyllas i för personal."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private static void Validate(CreatePersonRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors["name"] = ["Namn måste fyllas i."];
        }
        else if (request.Name.Trim().Length > NameMaxLength)
        {
            errors["name"] = [$"Namn får vara högst {NameMaxLength} tecken."];
        }

        // Bara personal behöver e-post, roll och lösenord
        if (request.IsStaff)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                errors["email"] = ["E-post måste fyllas i för personal."];
            }

            if (request.Role is not (Roles.Admin or Roles.Employee or Roles.Customer))
            {
                errors["role"] = ["Roll måste vara Admin, Employee eller Customer."];
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors["password"] = ["Lösenord måste fyllas i för personal."];
            }
            // Lösenordsreglerna (längd, siffra ...) kontrolleras av Identity i AccountService
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private static PersonDto ToDto(Person person, Dictionary<string, AccountInfo> staffAccounts)
    {
        AccountInfo? account = null;
        if (person.AppUserId is not null)
        {
            staffAccounts.TryGetValue(person.AppUserId, out account);
        }

        return new PersonDto(person.Id, person.Name, person.IsStaff, account?.Email, account?.Role, person.AppUserId);
    }
}
