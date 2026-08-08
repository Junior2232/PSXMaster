using PSXMaster.Common;

namespace PSXMaster.Views;
public sealed partial class DeleteGameContentDialog : ContentDialog
{
    internal List<int> _selectedItems;
    public DeleteGameContentDialog()
    {
        this.InitializeComponent();

        DialogHelper.ApplyAppTheme(this);
    }

    private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        OnPrimaryButtonInvoked();
    }

    private async void OnPrimaryButtonInvoked()
    {
        try
        {
            await GameRepository.DeleteAsync(_selectedItems);
            Growl.SuccessGlobal("Selected Items Deleted");
        }
        catch (Exception ex)
        {
            LogAndReportError(ex);
        }
    }

    private void OnEnterInvoked(Microsoft.UI.Xaml.Input.KeyboardAccelerator sender, Microsoft.UI.Xaml.Input.KeyboardAcceleratorInvokedEventArgs args)
    {
        OnPrimaryButtonInvoked();
        this.Hide();
    }
}
