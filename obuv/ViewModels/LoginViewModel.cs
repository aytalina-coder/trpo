using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using obuv.Data;
using obuv.Views;
using System.Threading.Tasks;

namespace obuv.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    
    [ObservableProperty] private string _loginInput = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public LoginViewModel(DatabaseService db) => _db = db;

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(LoginInput)) { ErrorMessage = "Введите логин."; return; }

        try
        {
            var success = await _db.LoginAsync(LoginInput);
            if (!success) { ErrorMessage = "Пользователь не найден!"; return; }

            var mainWindow = new MainWindow { DataContext = new MainWindowViewModel(_db) };
            mainWindow.Show();
            
            if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow?.Close();
                desktop.MainWindow = mainWindow;
            }
        }
        catch (System.Exception ex) { ErrorMessage = $"Ошибка: {ex.Message}"; }
    }
}