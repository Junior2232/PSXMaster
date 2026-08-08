namespace PSXMaster.Core;

public class LocalFile
{
    public LocalFile(string? filepath)
    {
        if (!File.Exists(filepath))
        {
            throw new FileNotFoundException($"The local file '{filepath}' does not exist.", filepath);
        }

        Filepath = filepath;
        FileStream = File.OpenRead(filepath);
        LastModified = File.GetLastWriteTime(filepath);
        Filesize = FileStream.Length;
    }

    public string? Filepath { get; private set; }

    public long Filesize { get; private set; }

    public FileStream? FileStream { get; private set; }

    public DateTime LastModified { get; private set; }
}
