using Windows.ApplicationModel.DataTransfer;

namespace PSXMaster.Common;
public static class ClipboardHelper
{
    public static void CopyText(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var package = new DataPackage();
        package.SetText(text);
        Clipboard.SetContent(package);
    }
}
