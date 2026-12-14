## Konfiguration och hemligheter

Lösenord och connection strings får **aldrig** ligga i `appsettings.json` eller annars i git.
Lägg dem i **User Secrets** när du utvecklar och i **miljövariabler** i produktion.

| Nyckel | Vad | Krävs |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | Connection string till SQL Server | Ja |
| `AdminAccount:Email` | E-post för första admin-kontot | Ja, första gången |
| `AdminAccount:Password` | Lösenord för första admin-kontot (minst 10 tecken, stor + liten bokstav, siffra och specialtecken) | Ja, första gången |
| `AdminAccount:FullName` | Namn på admin-kontot (standard: "Admin") | Nej |
| `Cors:AllowedOrigins` | Adresser som frontend körs på, t.ex. `https://kalender.example.se` | Ja i produktion |

Admin-kontot skapas bara om det inte redan finns. Efter första starten kan
`AdminAccount:Password` tas bort, och admin byter lösenord i appen.

### Utveckling – User Secrets

Kör i mappen `src/CalendarManagement.API`:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=CalendarManagement;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "AdminAccount:Email" "admin@example.se"
dotnet user-secrets set "AdminAccount:Password" "<välj ett eget lösenord>"
dotnet user-secrets set "AdminAccount:FullName" "Admin"
```

I Visual Studio: högerklicka på **CalendarManagement.API → Manage User Secrets**.
Filen sparas på din dator (utanför projektmappen) och hamnar aldrig i git.

Visa vad som är sparat: `dotnet user-secrets list`

### Produktion – miljövariabler

`:` skrivs som `__` (två understreck) i miljövariabler:

```
ConnectionStrings__DefaultConnection=Server=...;Database=...;User Id=...;Password=...
AdminAccount__Email=admin@foretag.se
AdminAccount__Password=<starkt lösenord>
AdminAccount__FullName=Admin
Cors__AllowedOrigins__0=https://kalender.foretag.se
```

### Inloggning – skydd

- **Lockout:** ett konto låses i 15 minuter efter 5 felaktiga lösenord.
- **Rate limiting:** `POST /api/auth/login` tillåter högst 10 försök per minut och IP-adress.
  Fler försök ger `429 Too Many Requests`.
- **CORS:** `AllowCredentials()` är på, så att inloggningscookien skickas även om
  frontend och backend ligger på olika domäner. Därför måste `Cors:AllowedOrigins`
  innehålla frontendens exakta adress (`*` fungerar inte).
- **Cookie `SameSite=Strict`:** fungerar när frontend och backend har samma huvuddomän,
  t.ex. `kalender.foretag.se` och `api.foretag.se`. Ligger de på helt olika domäner
  skickas cookien inte alls, och då måste `SameSite` ändras till `None` (kräver HTTPS).