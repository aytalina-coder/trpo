using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.Data;
using obuv.Models;
using System;

namespace obuv.Views.Controls;

public partial class AuthUC : UserControl
{
    public AuthUC()
    {
        InitializeComponent();
    }

    private async void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var login = LoginTextBox.Text;
        var password = PasswordTextBox.Text;

        // Проверка на пустые поля (если оба пустые - вход как гость)
        if (string.IsNullOrWhiteSpace(login) && string.IsNullOrWhiteSpace(password))
        {
            UserSession.UserId = 0;
            UserSession.FullName = "Гость";
            UserSession.RoleName = "Гость";
            
            ErrorTextBlock.IsVisible = false;
            
            // Настраиваем шапку
            App.MainWindow.UsernameTextBlock.Text = "Гость";
            App.MainWindow.ExitButton.IsVisible = true;
            
            // Открываем каталог
            App.MainWindow.OpenPage(new MainUC(), "Список товаров");
            return;
        }

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ErrorTextBlock.Text = "Введите логин и пароль";
            ErrorTextBlock.IsVisible = true;
            return;
        }

        var connectionString = "DataSource=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root";
        var db = new DatabaseService(connectionString);

        bool success = await db.LoginAsync(login); 

        if (success)
        {
            ErrorTextBlock.IsVisible = false;
            
            App.MainWindow.UsernameTextBlock.Text = UserSession.FullName;
            App.MainWindow.ExitButton.IsVisible = true;
            
            App.MainWindow.OpenPage(new MainUC(), "Список товаров");
        }
        else
        {
            ErrorTextBlock.Text = "Неверный логин или пароль";
            ErrorTextBlock.IsVisible = true;
        }
    }
}