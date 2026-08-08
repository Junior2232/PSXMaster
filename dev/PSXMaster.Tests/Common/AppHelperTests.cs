using PSXMaster.Common;
using PSXMaster.Models;
using Xunit;

namespace PSXMaster.Tests.Common;

public class AppHelperTests
{
    [Fact]
    public void GetGameDetails_ParsesPs4GameFromLocalPath()
    {
        string file = Path.Combine("games", "MyGame", "EP4497-CUSA12345_00-GAME0000000000.pkg");

        Game game = AppHelper.GetGameDetails(file);

        Assert.Equal("CUSA12345", game.TitleID);
        Assert.Equal("MyGame", game.Title);
        Assert.Equal(Path.Combine("games", "MyGame"), game.LocalPath);
        Assert.Equal(PSXMaster.Models.Console.PS4, game.Console);
    }

    [Fact]
    public void GetGameDetails_ParsesPs5GameFromLocalPath()
    {
        string file = Path.Combine("games", "MyGame", "EP4497-PPSA12345_00-GAME0000000000.pkg");

        Game game = AppHelper.GetGameDetails(file);

        Assert.Equal("PPSA12345", game.TitleID);
        Assert.Equal(PSXMaster.Models.Console.PS5, game.Console);
    }

    [Fact]
    public void GetGameDetails_UsesFullUrlAsLocalPathForRemoteFiles()
    {
        string url = "http://host/path/EP4497-CUSA12345_00-GAME0000000000.pkg";

        Game game = AppHelper.GetGameDetails(url);

        Assert.Equal(url, game.LocalPath);
        Assert.Equal("CUSA12345", game.TitleID);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("game.pkg")]
    public void GetGameDetails_ReturnsNullForUnparsableInput(string file)
    {
        Assert.Null(AppHelper.GetGameDetails(file));
    }

    [Theory]
    [InlineData("http://host/path/game.pkg", true)]
    [InlineData("https://host/path/game.pkg", true)]
    [InlineData("ftp://host/path/game.pkg", false)]
    [InlineData("host/path/game.pkg", false)]
    [InlineData("", false)]
    public void IsValidUrl_AcceptsOnlyAbsoluteHttpUrls(string url, bool expected)
    {
        Assert.Equal(expected, AppHelper.IsValidUrl(url));
    }
}
