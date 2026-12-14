using System;
using Avalonia;

namespace obuv;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            // Если приложение упало, мы увидим это в консоли
            Console.WriteLine("КРИТИЧЕСКАЯ ОШИБКА ПРИ ЗАПУСКЕ:");
            Console.WriteLine(ex.ToString());
            Console.ReadLine(); // Чтобы консоль не закрылась сразу
        }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}