namespace PSXMaster.Tests;

/// <summary>
/// Creates a unique directory under the temp folder and deletes it when disposed.
/// </summary>
public sealed class TempDirectory : IDisposable
{
    public TempDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"PSXMaster.Tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    public string CreateFile(string relativeDirectory, string fileName, string content = "psxmaster")
    {
        string directory = System.IO.Path.Combine(Path, relativeDirectory);
        Directory.CreateDirectory(directory);
        string filePath = System.IO.Path.Combine(directory, fileName);
        File.WriteAllText(filePath, content);
        return filePath;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Path, true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
