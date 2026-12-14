using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using obuv.Views;

namespace obuv;

public partial class App : Application
{
    // Глобальная ссылка на главное окно
    public static MainWindow MainWindow = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            MainWindow = new MainWindow();
            desktop.MainWindow = MainWindow;
        }
        base.OnFrameworkInitializationCompleted();
    }
}