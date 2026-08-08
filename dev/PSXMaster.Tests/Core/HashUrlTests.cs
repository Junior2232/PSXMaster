using PSXMaster.Core;
using Xunit;

namespace PSXMaster.Tests.Core;

public class HashUrlTests
{
    private const string DefaultRule = "*.pkg|*.pup";

    private readonly HashUrl _hashUrl = new();

    [Theory]
    [InlineData("http://gs2.ww.prod.dl.playstation.net/gs2/prod/CUSA12345/EP4497-CUSA12345_00-GAME0000000000.pkg", "EP4497-CUSA12345_00-GAME0000000000.pkg")]
    [InlineData("http://host/path/PS5UPDATE.PUP", "")]
    [InlineData("http://host/path/update.pup", "update.pup")]
    public void GetUrlFileName_ReturnsFileNameForMatchingRule(string url, string expected)
    {
        Assert.Equal(expected, _hashUrl.GetUrlFileName(url, DefaultRule));
    }

    [Fact]
    public void GetUrlFileName_TruncatesAnythingAfterTheRuleSuffix()
    {
        string url = "http://host/path/EP4497-CUSA12345_00-GAME.pkg?token=abc&expires=1";

        Assert.Equal("EP4497-CUSA12345_00-GAME.pkg", _hashUrl.GetUrlFileName(url, DefaultRule));
    }

    [Fact]
    public void GetUrlFileName_ReturnsEmptyWhenNoRuleMatches()
    {
        Assert.Equal(string.Empty, _hashUrl.GetUrlFileName("http://host/path/game.zip", DefaultRule));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("||")]
    public void GetUrlFileName_ReturnsEmptyForMissingRule(string rule)
    {
        Assert.Equal(string.Empty, _hashUrl.GetUrlFileName("http://host/path/game.pkg", rule));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GetUrlFileName_ReturnsEmptyForMissingUrl(string url)
    {
        Assert.Equal(string.Empty, _hashUrl.GetUrlFileName(url, DefaultRule));
    }

    [Fact]
    public void PsnLocalPath_FindsFileInSubDirectory()
    {
        using TempDirectory directory = new();
        string expected = directory.CreateFile(Path.Combine("PS4", "MyGame"), "EP4497-CUSA12345_00-GAME.pkg");

        string actual = _hashUrl.PsnLocalPath("http://host/path/EP4497-CUSA12345_00-GAME.pkg", true, directory.Path, DefaultRule);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PsnLocalPath_ReturnsEmptyWhenAutoFindIsDisabled()
    {
        using TempDirectory directory = new();
        directory.CreateFile("PS4", "EP4497-CUSA12345_00-GAME.pkg");

        Assert.Equal(string.Empty, _hashUrl.PsnLocalPath("http://host/path/EP4497-CUSA12345_00-GAME.pkg", false, directory.Path, DefaultRule));
    }

    [Fact]
    public void PsnLocalPath_ReturnsEmptyWhenFileIsNotPresent()
    {
        using TempDirectory directory = new();

        Assert.Equal(string.Empty, _hashUrl.PsnLocalPath("http://host/path/EP4497-CUSA12345_00-GAME.pkg", true, directory.Path, DefaultRule));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("/directory/that/does/not/exist")]
    public void PsnLocalPath_ReturnsEmptyForUnusableDirectory(string directory)
    {
        Assert.Equal(string.Empty, _hashUrl.PsnLocalPath("http://host/path/EP4497-CUSA12345_00-GAME.pkg", true, directory, DefaultRule));
    }
}
