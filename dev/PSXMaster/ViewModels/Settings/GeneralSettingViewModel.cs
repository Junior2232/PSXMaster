using PSXMaster.Common;

namespace PSXMaster.ViewModels;
public partial class GeneralSettingViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string DatabaseFolderPath { get; set; } = Settings.DBPath;

    [ObservableProperty]
    public partial string LocalFileFolderPath { get; set; } = Settings.LocalFileDirectory;

    [RelayCommand]
    public async Task OnChooseLocalFileFolderPathAsync()
    {
        var path = await StorageHelper.PickFolderPathAsync();
        if (path is not null)
        {
            Settings.LocalFileDirectory = path;
            LocalFileFolderPath = path;
        }
    }

    [RelayCommand]
    public void OnLaunchLocalFileFolderPath()
    {
        StorageHelper.RevealInExplorer(Settings.LocalFileDirectory);
    }

    [RelayCommand]
    public async Task OnChooseDatabasePathAsync()
    {
        var path = await StorageHelper.PickFilePathAsync(".db");
        if (path is not null)
        {
            Settings.DBPath = path;
            DatabaseFolderPath = path;
        }
    }

    [RelayCommand]
    public void OnLaunchDatabasePath()
    {
        StorageHelper.RevealInExplorer(Settings.DBPath);
    }
}
