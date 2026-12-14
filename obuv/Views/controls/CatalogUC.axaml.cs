using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.Models;
using obuv.ViewModels;

namespace obuv.Views.Controls;

public partial class CatalogUC : UserControl
{
    public CatalogUC()
    {
        InitializeComponent();
        
        var connectionString = "DataSource=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root";
        DataContext = new MainWindowViewModel(new Data.DatabaseService(connectionString));
    }

    private void OnAddToCartClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is ProductDisplay product)
        {
            if (DataContext is MainWindowViewModel vm)
                vm.AddToCart(product);
        }
    }

    private async void OnCheckoutClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
            await vm.CheckoutAsync();
    }

    // Переход к экрану заказов
    private void OnOrdersClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.OpenPage(new OrderUC(), "Заказы");
    }
}