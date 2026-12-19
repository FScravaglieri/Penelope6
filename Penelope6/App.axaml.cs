using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Penelope6.ViewModels;
using Penelope6.Views;

namespace Penelope6;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        var vm = new MainViewModel();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var splash = new SplashWindow { DataContext = vm };
            desktop.MainWindow = splash;
            splash.Show();

            await vm.InizializzaAppAsync();

            var mainWindow = new MainWindow { DataContext = vm };
            desktop.MainWindow = mainWindow;
            mainWindow.Show();
            splash.Close();
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView { DataContext = vm };
            _ = vm.InizializzaAppAsync();
        }

        base.OnFrameworkInitializationCompleted();
    }

}
