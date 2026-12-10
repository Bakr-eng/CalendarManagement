using System.Globalization;

namespace CalendarManagement.Application.Validation;

// Kontrollerar och formaterar svenska personnummer och organisationsnummer.
// Metoderna returnerar det formaterade numret, eller null om numret är ogiltigt.
public static class IdentityNumberValidator
{
    private const int CoordinationNumberDayOffset = 60;

    // Personnummer eller samordningsnummer: 12 siffror (ÅÅÅÅMMDDXXXX),
    // med eller utan bindestreck. Returnerar t.ex. "19121212-1212"
    public static string? NormalizePersonalNumber(string input)
    {
        var digits = DigitsOnly(input);
        if (digits is null || digits.Length != 12)
        {
            return null;
        }

        if (!IsValidBirthDate(digits[..8]))
        {
            return null;
        }

        // Kontrollsiffran räknas på de 10 sista siffrorna (ÅÅMMDDXXXX)
        if (!IsValidLuhn(digits[2..]))
        {
            return null;
        }

        return $"{digits[..8]}-{digits[8..]}";
    }

    // Organisationsnummer: 10 siffror (NNNNNNXXXX), med eller utan bindestreck.
    // Returnerar t.ex. "556012-5790"
    public static string? NormalizeOrganisationNumber(string input)
    {
        var digits = DigitsOnly(input);
        if (digits is null || digits.Length != 10)
        {
            return null;
        }

        // Tredje siffran är alltid 2 eller högre i ett organisationsnummer
        if (digits[2] < '2')
        {
            return null;
        }

        if (!IsValidLuhn(digits))
        {
            return null;
        }

        return $"{digits[..6]}-{digits[6..]}";
    }

    // "19121212-1212" -> "19121212-****"
    public static string MaskPersonalNumber(string personalNumber) =>
        personalNumber.Length > 9 ? personalNumber[..9] + "****" : personalNumber;

    // "ÅÅÅÅMMDD" måste vara ett riktigt datum som inte ligger i framtiden.
    // Dag 61–91 = samordningsnummer: dra av 60 innan datumet kontrolleras.
    private static bool IsValidBirthDate(string yyyyMMdd)
    {
        var day = int.Parse(yyyyMMdd[6..]);
        if (day > CoordinationNumberDayOffset)
        {
            day -= CoordinationNumberDayOffset;
        }

        var dateText = $"{yyyyMMdd[..6]}{day:00}";

        var isDate = DateTime.TryParseExact(
            dateText, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate);

        return isDate && birthDate <= DateTime.Today;
    }

    // Luhn-algoritmen (10-modulmetoden): varannan siffra gånger 2 (med början på den första),
    // summera siffrorna i resultaten. Summan ska vara delbar med 10.
    // Exempel 8112189876: 7+1+2+2+2+8+9+8+5+6 = 50 -> giltigt.
    private static bool IsValidLuhn(string digits)
    {
        var sum = 0;

        for (var i = 0; i < digits.Length; i++)
        {
            var value = (digits[i] - '0') * (i % 2 == 0 ? 2 : 1);
            sum += value > 9 ? value - 9 : value; // t.ex. 14 -> 1 + 4 = 5
        }

        return sum % 10 == 0;
    }

    // Tar bort bindestreck och mellanslag. Returnerar null om något annat än siffror finns kvar.
    private static string? DigitsOnly(string input)
    {
        var cleaned = input.Replace("-", "").Replace(" ", "");
        return cleaned.Length > 0 && cleaned.All(char.IsAsciiDigit) ? cleaned : null;
    }
}
