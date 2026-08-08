using PSXMaster.Common;
using Windows.System;

namespace PSXMaster.Views;

public sealed partial class GameTransferPage : Page
{
    public GameTransferViewModel ViewModel { get; }
    public static GameTransferPage Instance { get; private set; }
    public GameTransferPage()
    {
        ViewModel = App.GetService<GameTransferViewModel>();
        this.InitializeComponent();
        Instance = this;
    }

    private async void OnLaunchFolder(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(Settings.LocalFileDirectory) || !Directory.Exists(Settings.LocalFileDirectory))
        {
            ShowMessage("directory not found", "Please select a valid directory", InfoBarSeverity.Error);
            return;
        }

        await Launcher.LaunchFolderPathAsync(Settings.LocalFileDirectory);
    }

    public void ShowMessage(string title, string message, InfoBarSeverity severity)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            MainStatus.Title = title;
            MainStatus.Message = message;
            MainStatus.Severity = severity;
            MainStatus.IsOpen = true;
        });
    }

    private async void BtnChangeDirectory_Click(object sender, RoutedEventArgs e)
    {
        var path = await StorageHelper.PickFolderPathAsync();
        if (path != null)
        {
            Settings.LocalFileDirectory = path;
            WorkingDirectoryInfo.Message = path;
        }
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
#if DEBUG
        DebugButton.Visibility = Visibility.Visible;
#else
        DebugButton.Visibility = Visibility.Collapsed;
#endif
    }

    private void ComboBox_Loaded(object sender, RoutedEventArgs e)
    {
        SelectCurrentBufferItem(sender);
    }
}
