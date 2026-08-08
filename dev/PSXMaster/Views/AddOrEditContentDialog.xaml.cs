using PSXMaster.Common;

namespace PSXMaster.Views;
public sealed partial class AddOrEditContentDialog : ContentDialog
{
    public string GameId
    {
        get { return (string)GetValue(GameIdProperty); }
        set { SetValue(GameIdProperty, value); }
    }

    public static readonly DependencyProperty GameIdProperty =
        DependencyProperty.Register(nameof(GameId), typeof(string), typeof(AddOrEditContentDialog), new PropertyMetadata(null));

    public string GameTitle
    {
        get { return (string)GetValue(GameTitleProperty); }
        set { SetValue(GameTitleProperty, value); }
    }

    public static readonly DependencyProperty GameTitleProperty =
        DependencyProperty.Register(nameof(GameTitle), typeof(string), typeof(AddOrEditContentDialog), new PropertyMetadata(null));

    public string Link
    {
        get { return (string)GetValue(LinkProperty); }
        set { SetValue(LinkProperty, value); }
    }

    public static readonly DependencyProperty LinkProperty =
        DependencyProperty.Register(nameof(Link), typeof(string), typeof(AddOrEditContentDialog), new PropertyMetadata(null));

    internal int baseItemId;
    internal DialogType _dialogType;
    public AddOrEditContentDialog(DialogType dialogType)
    {
        this.InitializeComponent();

        DialogHelper.ApplyAppTheme(this);

        this._dialogType = dialogType;
        if (dialogType == DialogType.Add)
        {
            Title = "Add New Game";
            PrimaryButtonText = "Save [Enter]";
        }
        else
        {
            Title = "Update Game";
            PrimaryButtonText = "Update [Enter]";
        }
    }

    private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        OnPrimaryButtonInvoked();
    }

    private void OnEnterInvoked(Microsoft.UI.Xaml.Input.KeyboardAccelerator sender, Microsoft.UI.Xaml.Input.KeyboardAcceleratorInvokedEventArgs args)
    {
        OnPrimaryButtonInvoked();
    }

    private async void OnPrimaryButtonInvoked()
    {
        if (string.IsNullOrEmpty(this.GameId) || string.IsNullOrEmpty(this.GameTitle))
        {
            Growl.ErrorGlobal("GameId or Title is null or empty");
            return;
        }

        try
        {
            if (_dialogType == DialogType.Add)
            {
                if (await GameRepository.AddIfNotExistsAsync(this.GameId, this.GameTitle, this.Link))
                {
                    Growl.SuccessGlobal($"{GameId} Added");

                    GameId = string.Empty;
                    GameTitle = string.Empty;
                    Link = string.Empty;
                }
            }
            else
            {
                if (await GameRepository.UpdateAsync(baseItemId, this.GameId, this.GameTitle, this.Link))
                {
                    this.Hide();
                    Growl.SuccessGlobal($"{GameId} Updated");
                }
            }
        }
        catch (Exception ex)
        {
            LogAndReportError(ex);
        }
    }
}
public enum DialogType
{
    Add,
    Edit
}
