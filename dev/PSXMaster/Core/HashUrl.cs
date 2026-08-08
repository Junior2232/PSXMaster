namespace PSXMaster.Core;

public partial class HashUrl
{
    private static HashUrl? _instance;
    private static readonly object Lock = new();

    public static HashUrl Instance()
    {
        if (_instance == null)
        {
            lock (Lock)
            {
                _instance = new HashUrl();
            }
        }

        return _instance;
    }

    public string PsnLocalPath(string psnurl)
    {
        return PsnLocalPath(psnurl, Settings.IsAutoFindFile, Settings.LocalFileDirectory, Settings.Rule);
    }

    public string GetUrlFileName(string psnurl)
    {
        return GetUrlFileName(psnurl, Settings.Rule);
    }
}
