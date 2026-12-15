using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using FitApp_Test_1.ViewModels;
using FitApp_Test_1.Views;

namespace FitApp_Test_1;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
           
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(new Services.FitAppRepository()),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}