using PSXMaster.Models;

namespace PSXMaster.Common;
public static partial class AppHelper
{
    public static Game GetGameDetails(string file)
    {
        if (string.IsNullOrEmpty(file))
        {
            return null;
        }

        string[] fileNameParts = Path.GetFileName(file).Split('-');
        if (fileNameParts.Length < 2)
        {
            return null;
        }

        string? titleID = fileNameParts[1].Replace("_00", "");

        string? filePath = Path.GetDirectoryName(file)!;

        if (IsValidUrl(file))
        {
            filePath = file;
        }

        string? title = Directory.GetParent(file)?.Name;
        var console = titleID.Contains("CUSA") ? Models.Console.PS4 : Models.Console.PS5;
        return new Game
        {
            TitleID = titleID,
            Title = title,
            LocalPath = filePath,
            Console = console
        };
    }

    public static bool IsValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult)
               && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}
