using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.Data;
using obuv.Models;
using obuv.ViewModels;
using System;

namespace obuv.Views.Controls;

public partial class OrderUC : UserControl
{
    private readonly DatabaseService _db;
    private OrderDisplay? _selectedOrder;

    public OrderUC()
    {
        InitializeComponent();
        _db = new DatabaseService("DataSource=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root");
        
        // Подписываемся на загрузку
        this.Loaded += OrderUC_Loaded;
    }

    private async void OrderUC_Loaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            var vm = new MainWindowViewModel(_db);
            await vm.LoadOrders();
            DataContext = vm;

            // Проверка ролей
            if (UserSession.RoleName == "Авторизованный пользователь" || UserSession.UserId == 0)
            {
                ButtonPanel.IsVisible = false; // Клиент и Гость не видят кнопок
            }
            else if (UserSession.RoleName == "Менеджер" || UserSession.RoleName == "Администратор")
            {
                ButtonPanel.IsVisible = true;
                DeleteButton.IsVisible = UserSession.RoleName == "Администратор"; 
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ОШИБКА ЗАГРУЗКИ ЗАКАЗОВ: {ex.Message}");
        }
    }

    private void OrderListBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (OrderListBox.SelectedItem is OrderDisplay order)
        {
            _selectedOrder = order;
        }
    }

    private void AddButton_OnClick(object? sender, RoutedEventArgs e) { }
    private void EditButton_OnClick(object? sender, RoutedEventArgs e) { }
    private void DeleteButton_OnClick(object? sender, RoutedEventArgs e) { }
}