namespace PSXMaster.Common;
public static class DialogHelper
{
    public static void ApplyAppTheme(ContentDialog dialog)
    {
        dialog.XamlRoot = App.MainWindow.Content.XamlRoot;
        dialog.RequestedTheme = App.GetService<IThemeService>().ElementTheme;
    }
}
