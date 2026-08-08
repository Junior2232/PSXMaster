using PSXMaster.Common;
using PSXMaster.Database;
using PSXMaster.Services;

namespace PSXMaster;

public partial class App : Application
{
    public static Window MainWindow = Window.Current;
    public new static App Current => (App)Application.Current;
    public IServiceProvider Services { get; }
    public IJsonNavigationService NavService => GetService<IJsonNavigationService>();
    public IThemeService ThemeService => GetService<IThemeService>();

    public static T GetService<T>() where T : class
    {
        if ((App.Current as App)!.Services.GetService(typeof(T)) is not T service)
        {
            throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
        }

        return service;
    }

    public App()
    {
        Services = ConfigureServices();
        this.InitializeComponent();

        if (Settings.UseDeveloperMode)
        {
            ConfigureLogger();
        }

        RegisterGlobalExceptionHandlers();

        try
        {
            if (!Directory.Exists(Settings.LocalFileDirectory))
            {
                Directory.CreateDirectory(Settings.LocalFileDirectory);
            }
        }
        catch (Exception ex)
        {
            Logger?.Error(ex, "Unable to create the local file directory {LocalFileDirectory}", Settings.LocalFileDirectory);
        }
    }

    private void RegisterGlobalExceptionHandlers()
    {
        UnhandledException += (s, e) => Logger?.Fatal(e.Exception, "UnhandledException");

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            Logger?.Fatal(e.ExceptionObject as Exception, "Unhandled exception in the current AppDomain");

        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            Logger?.Error(e.Exception, "Unobserved task exception");
            e.SetObserved();
        };
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<IJsonNavigationService, JsonNavigationService>();
        services.AddSingleton<IPSXMasterService, PSXMasterService>();

        services.AddTransient<GameDetailsViewModel>();
        services.AddTransient<GameTransferViewModel>();
        services.AddTransient<QueueGamesViewModel>();
        services.AddTransient<GeneralSettingViewModel>();
        services.AddTransient<AppUpdateSettingViewModel>();
        services.AddTransient<AboutUsSettingViewModel>();

        return services.BuildServiceProvider();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();

        string filename = Constants.DatabaseFilePath;
        if (!string.IsNullOrEmpty(Settings.DBPath))
        {
            filename = $"{Settings.DBPath}";
        }

        try
        {
            DbBootstrapper.EnsureDatabaseExists(filename);
        }
        catch (Exception ex)
        {
            Logger?.Fatal(ex, "Unable to initialize the database at {DatabasePath}", filename);
            throw;
        }

        PSXMasterDbContext.DatabasePath = filename;

        if (ThemeService != null)
        {
            ThemeService.Initialize(MainWindow);
        }

#if DEBUG
        ProcessInfoHelper.IsDebug = true;
#else
        ProcessInfoHelper.IsDebug = false;
#endif
        MainWindow.Title = MainWindow.AppWindow.Title = ProcessInfoHelper.ProductNameAndVersion;

        MainWindow.AppWindow.SetIcon("Assets/AppIcon.ico");
        MainWindow.AppWindow.SetTaskbarIcon("Assets/AppIcon.ico");

        MainWindow.Activate();
    }
}

