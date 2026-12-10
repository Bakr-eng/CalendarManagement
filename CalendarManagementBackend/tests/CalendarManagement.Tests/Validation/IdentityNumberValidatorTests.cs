using CalendarManagement.Application.Validation;

namespace CalendarManagement.Tests.Validation;

// IdentityNumberValidator har inga beroenden – inga mockar behövs.
public class IdentityNumberValidatorTests
{
    // ---------- Personnummer ----------

    [Theory]
    [InlineData("19121212-1212", "19121212-1212")] // med bindestreck
    [InlineData("191212121212", "19121212-1212")]  // utan bindestreck
    [InlineData("19811218 9876", "19811218-9876")] // med mellanslag
    [InlineData("20050101-1233", "20050101-1233")] // 2000-talet
    public void NormalizePersonalNumber_Valid_ReturnsFormatted(string input, string expected)
    {
        Assert.Equal(expected, IdentityNumberValidator.NormalizePersonalNumber(input));
    }

    [Theory]
    [InlineData("19121212-1213")] // fel kontrollsiffra (Luhn)
    [InlineData("19811218-9877")] // fel kontrollsiffra (Luhn)
    [InlineData("19121332-1212")] // månad 13 finns inte
    [InlineData("19120230-1212")] // 30 februari finns inte
    [InlineData("29991212-1212")] // datum i framtiden
    [InlineData("121212-1212")]   // bara 10 siffror
    [InlineData("1912121212123")] // 13 siffror
    [InlineData("19121212-12AB")] // bokstäver
    [InlineData("")]              // tomt
    public void NormalizePersonalNumber_Invalid_ReturnsNull(string input)
    {
        Assert.Null(IdentityNumberValidator.NormalizePersonalNumber(input));
    }

    // ---------- Samordningsnummer (dag + 60) ----------

    [Theory]
    [InlineData("19121272-1219", "19121272-1219")] // 12 december 1912, dag 12 + 60 = 72
    [InlineData("191212721219", "19121272-1219")]  // utan bindestreck
    public void NormalizePersonalNumber_ValidCoordinationNumber_ReturnsFormatted(string input, string expected)
    {
        Assert.Equal(expected, IdentityNumberValidator.NormalizePersonalNumber(input));
    }

    [Theory]
    [InlineData("19121272-1212")] // fel kontrollsiffra
    [InlineData("19120292-1212")] // dag 92 - 60 = 32 finns inte
    public void NormalizePersonalNumber_InvalidCoordinationNumber_ReturnsNull(string input)
    {
        Assert.Null(IdentityNumberValidator.NormalizePersonalNumber(input));
    }

    // ---------- Organisationsnummer ----------

    [Theory]
    [InlineData("556012-5790", "556012-5790")] // med bindestreck
    [InlineData("5560125790", "556012-5790")]  // utan bindestreck
    [InlineData("556036-0793", "556036-0793")]
    [InlineData("202100-5489", "202100-5489")] // tredje siffran = 2 (lägsta tillåtna)
    public void NormalizeOrganisationNumber_Valid_ReturnsFormatted(string input, string expected)
    {
        Assert.Equal(expected, IdentityNumberValidator.NormalizeOrganisationNumber(input));
    }

    [Theory]
    [InlineData("556012-5791")] // fel kontrollsiffra (Luhn)
    [InlineData("551212-1212")] // tredje siffran är under 2
    [InlineData("556012-579")]  // bara 9 siffror
    [InlineData("16556012-5790")] // 12 siffror
    [InlineData("55601A-5790")] // bokstav
    [InlineData("")]            // tomt
    public void NormalizeOrganisationNumber_Invalid_ReturnsNull(string input)
    {
        Assert.Null(IdentityNumberValidator.NormalizeOrganisationNumber(input));
    }

    // ---------- Maskning ----------

    [Theory]
    [InlineData("19121212-1212", "19121212-****")]
    [InlineData("19121272-1219", "19121272-****")]
    [InlineData("1912", "1912")] // för kort – lämnas som det är
    public void MaskPersonalNumber_HidesLastFourDigits(string input, string expected)
    {
        Assert.Equal(expected, IdentityNumberValidator.MaskPersonalNumber(input));
    }
}
