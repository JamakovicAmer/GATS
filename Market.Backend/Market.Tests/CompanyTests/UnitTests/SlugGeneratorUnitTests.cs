using Market.Application.Common;

namespace Market.Tests.CompanyTests.UnitTests;

/// <summary>
/// Company slugs are part of public links, so they must be predictable and unique.
/// </summary>
public class SlugGeneratorUnitTests
{
    [Theory]
    [InlineData("Acme", "acme")]
    [InlineData("  Čelik d.o.o.  Mostar ", "celik-d-o-o-mostar")]
    [InlineData("Đurđevak & Šipak", "djurdjevak-sipak")]
    [InlineData("ŽIČARA 2026!!", "zicara-2026")]
    [InlineData("--IT---Solutions--", "it-solutions")]
    public void Generate_RemovesDiacriticsAndJoinsWordsWithSingleDashes(string name, string expected)
    {
        Assert.Equal(expected, SlugGenerator.Generate(name, 150));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("!!! ???")]
    public void Generate_NothingUsable_ReturnsEmpty(string? name)
    {
        Assert.Equal(string.Empty, SlugGenerator.Generate(name, 150));
    }

    [Fact]
    public void Generate_LongName_IsCutWithoutTrailingDash()
    {
        // "abcd-efgh" cut to 5 characters would end with "-"
        Assert.Equal("abcd", SlugGenerator.Generate("abcd efgh", 5));
    }

    [Fact]
    public void MakeUnique_FreeSlug_IsReturnedUnchanged()
    {
        Assert.Equal("acme", SlugGenerator.MakeUnique("acme", new HashSet<string> { "other" }, 150));
    }

    [Fact]
    public void MakeUnique_TakenSlug_GetsFirstFreeNumber()
    {
        var taken = new HashSet<string> { "acme", "acme-2", "acme-3" };

        Assert.Equal("acme-4", SlugGenerator.MakeUnique("acme", taken, 150));
    }

    [Fact]
    public void MakeUnique_SuffixAlwaysFitsIntoMaxLength()
    {
        var taken = new HashSet<string> { "abcdefgh" };

        var result = SlugGenerator.MakeUnique("abcdefgh", taken, 8);

        Assert.Equal("abcdef-2", result);
        Assert.True(result.Length <= 8);
    }
}
