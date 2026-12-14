using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.Views.Controls; // Наша папка с UserControl

namespace obuv.Views;

public partial class MainWindow : Window
{
    private Stack<UserControl> _history = new Stack<UserControl>();
    private Stack<string> _historyTitle = new Stack<string>();

    public MainWindow()
    {
        InitializeComponent();
        
        // При запуске открываем экран авторизации
        OpenPage(new AuthUC(), "Авторизация");
    }

    public void OpenPage(UserControl page, string title)
    {
        if (MainContentControl.Content is UserControl current && TitleTextBlock.Text is string currentTitle)
        {
            _history.Push(current);
            _historyTitle.Push(currentTitle);
        }

        TitleTextBlock.Text = title;
        MainContentControl.Content = page;
        BackButton.IsVisible = _history.Count > 0;
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_history.Count > 0)
        {
            var page = _history.Pop();
            var title = _historyTitle.Pop();

            MainContentControl.Content = page;
            TitleTextBlock.Text = title;
            
            BackButton.IsVisible = _history.Count > 0;
        }
    }

    private void ExitButton_OnClick(object? sender, RoutedEventArgs e)
    {
        // Выход — возвращаемся на авторизацию и очищаем историю
        _history.Clear();
        OpenPage(new AuthUC(), "Авторизация");
        
        // Скрываем данные пользователя
        ExitButton.IsVisible = false;
        UsernameTextBlock.Text = "Гость";
    }
}