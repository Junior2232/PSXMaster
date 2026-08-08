using PSXMaster.Core;
using Xunit;

namespace PSXMaster.Tests.Core;

public class PSXToolsTests
{
    private const string DefaultRule = "*.pkg|*.pup";

    [Theory]
    [InlineData("http://host/path/EP4497-CUSA12345_00-GAME.pkg")]
    [InlineData("http://host/path/PS5UPDATE.PUP")]
    [InlineData("https://host/path/game.pkg?token=abc")]
    public void RegexUrl_MatchesRuleRegardlessOfCase(string url)
    {
        Assert.True(PSXTools.RegexUrl(url, DefaultRule));
    }

    [Theory]
    [InlineData("http://host/path/game.zip")]
    [InlineData("http://host/pkg/game")]
    public void RegexUrl_ReturnsFalseWhenNoRuleMatches(string url)
    {
        Assert.False(PSXTools.RegexUrl(url, DefaultRule));
    }

    [Fact]
    public void RegexUrl_MatchesAnyRuleInThePipeSeparatedList()
    {
        Assert.True(PSXTools.RegexUrl("http://host/path/update.pup", "*.json|*.pup"));
        Assert.False(PSXTools.RegexUrl("http://host/path/update.pup", "*.json|*.xml"));
    }

    [Fact]
    public void RegexUrl_TreatsDotsInRulesLiterally()
    {
        Assert.False(PSXTools.RegexUrl("http://host/path/gameXpkg", "*.pkg"));
    }

    [Theory]
    [InlineData(null, DefaultRule)]
    [InlineData("", DefaultRule)]
    [InlineData("http://host/path/game.pkg", null)]
    [InlineData("http://host/path/game.pkg", "")]
    [InlineData("http://host/path/game.pkg", "||")]
    public void RegexUrl_ReturnsFalseForMissingInput(string url, string rule)
    {
        Assert.False(PSXTools.RegexUrl(url, rule));
    }
}
