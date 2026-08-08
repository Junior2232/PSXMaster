using PSXMaster.Core;
using Xunit;

namespace PSXMaster.Tests.Core;

public class LocalFileTests
{
    [Fact]
    public void Constructor_ReadsMetadataForExistingFile()
    {
        using TempDirectory directory = new();
        string filePath = directory.CreateFile("PS5", "EP4497-PPSA12345_00-GAME.pkg", "0123456789");

        LocalFile localFile = new(filePath);

        using FileStream stream = localFile.FileStream!;
        Assert.Equal(filePath, localFile.Filepath);
        Assert.Equal(10, localFile.Filesize);
        Assert.Equal(File.GetLastWriteTime(filePath), localFile.LastModified);
        Assert.True(stream.CanRead);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_LeavesEverythingUnsetForMissingPath(string filePath)
    {
        LocalFile localFile = new(filePath);

        Assert.Null(localFile.Filepath);
        Assert.Null(localFile.FileStream);
        Assert.Equal(0, localFile.Filesize);
    }

    [Fact]
    public void Constructor_LeavesEverythingUnsetWhenFileDoesNotExist()
    {
        using TempDirectory directory = new();

        LocalFile localFile = new(Path.Combine(directory.Path, "missing.pkg"));

        Assert.Null(localFile.Filepath);
        Assert.Null(localFile.FileStream);
        Assert.Equal(0, localFile.Filesize);
    }
}
