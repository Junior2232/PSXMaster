using PSXMaster.Core;
using Xunit;

namespace PSXMaster.Tests.Core;

public class UrlInfoTests
{
    [Fact]
    public void Constructor_AssignsUrlAndReplacePath()
    {
        UrlInfo urlInfo = new("http://host/path/game.pkg", "/games/game.pkg");

        Assert.Equal("http://host/path/game.pkg", urlInfo.PsnUrl);
        Assert.Equal("/games/game.pkg", urlInfo.ReplacePath);
        Assert.Null(urlInfo.Host);
    }
}
