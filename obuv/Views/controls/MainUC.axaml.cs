using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.Data;
using obuv.Models;
using obuv.ViewModels;
using System;

namespace obuv.Views.Controls;

public partial class MainUC : UserControl
{
    private readonly DatabaseService _db;
    private ProductDisplay? _selectedProduct;

    public MainUC()
    {
        InitializeComponent();
        _db = new DatabaseService("DataSource=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root");
        this.Loaded += MainUC_Loaded;
    }

    private async void MainUC_Loaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            var vm = new MainWindowViewModel(_db);
            DataContext = vm;
            await vm.LoadData();

            // Проверка ролей
            if (UserSession.UserId == 0) // Гость
            {
                SearchPanel.IsVisible = false;
                ButtonPanel.IsVisible = false; // Скрываем всю панель
            }
            else if (UserSession.RoleName == "Авторизованный пользователь")
            {
                SearchPanel.IsVisible = true;
                ButtonPanel.IsVisible = true;
                AddButton.IsVisible = false;
                EditButton.IsVisible = false;
                DeleteButton.IsVisible = false;
                OrderButton.IsVisible = true; // Клиент видит свои заказы
            }
            else if (UserSession.RoleName == "Менеджер")
            {
                SearchPanel.IsVisible = true;
                ButtonPanel.IsVisible = true;
                AddButton.IsVisible = false;    
                EditButton.IsVisible = false;
                DeleteButton.IsVisible = false;
                OrderButton.IsVisible = true;   
            }
            else if (UserSession.RoleName == "Администратор")
            {
                SearchPanel.IsVisible = true;
                ButtonPanel.IsVisible = true;
                AddButton.IsVisible = true;
                EditButton.IsVisible = true;
                DeleteButton.IsVisible = true;
                OrderButton.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ОШИБКА ЗАГРУЗКИ: {ex.Message}");
        }
    }

    private void OnAddToCartClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is ProductDisplay product)
        {
            if (DataContext is MainWindowViewModel vm)
                vm.AddToCart(product);
        }
    }

    private void SearchTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
            vm.SearchText = SearchTextBox.Text ?? string.Empty;
    }

    private void SortComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e) { }
    private void SupplierFilterComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e) { }

    private void ProductListBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ProductListBox.SelectedItem is ProductDisplay product)
            _selectedProduct = product;
    }

    private void AddButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.OpenPage(new EditAddProductUC(), "Добавление товара");
    }

    private void EditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedProduct != null)
            App.MainWindow.OpenPage(new EditAddProductUC(_selectedProduct), "Редактирование товара");
        else
            ShowMessage("Выберите товар для редактирования!");
    }

    private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedProduct != null)
        {
            try
            {
                await _db.DeleteProductAsync(_selectedProduct.ProductId);
                if (DataContext is MainWindowViewModel vm)
                    await vm.LoadData();
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка удаления: {ex.Message}");
            }
        }
        else
        {
            ShowMessage("Выберите товар для удаления!");
        }
    }

    private void OrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.OpenPage(new OrderUC(), "Заказы");
    }

    private void ShowMessage(string text)
    {
        var dialog = new Window
        {
            Title = "Информация",
            Content = new TextBlock { Text = text, Margin = new Avalonia.Thickness(20) },
            Width = 300,
            Height = 120,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        dialog.ShowDialog(App.MainWindow);
    }
    
    private async void OnCheckoutClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            await vm.CheckoutAsync();
        }
    }
}