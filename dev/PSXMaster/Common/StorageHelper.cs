using System.Diagnostics;
using Microsoft.Windows.Storage.Pickers;

namespace PSXMaster.Common;
public static class StorageHelper
{
    public static async Task<string?> PickFolderPathAsync()
    {
        var picker = new FolderPicker(App.MainWindow.AppWindow.Id);
        var result = await picker.PickSingleFolderAsync();
        return result?.Path;
    }

    public static async Task<string?> PickFilePathAsync(params string[] fileTypeFilters)
    {
        var picker = new FileOpenPicker(App.MainWindow.AppWindow.Id);
        foreach (var filter in fileTypeFilters)
        {
            picker.FileTypeFilter.Add(filter);
        }

        var result = await picker.PickSingleFileAsync();
        return result?.Path;
    }

    public static void RevealInExplorer(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        Process.Start("explorer.exe", $"/select, {path}");
    }
}
