using CommunityToolkit.Mvvm.ComponentModel;
using obuv.Data;
using obuv.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace obuv.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DatabaseService _db;
    private ObservableCollection<ProductDisplay> _allProducts = new();

    [ObservableProperty] private ObservableCollection<ProductDisplay> _products = new();
    [ObservableProperty] private ObservableCollection<CartItem> _cart = new();
    [ObservableProperty] private ObservableCollection<OrderDisplay> _orders = new();
    [ObservableProperty] private string _userName = "";
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private string _message = string.Empty;

    public bool IsManager => UserSession.IsManager;

    public MainWindowViewModel(DatabaseService db)
    {
        _db = db;
        UserName = $"{UserSession.FullName} ({UserSession.RoleName})";
        // Загрузка теперь вызывается вручную из MainUC, чтобы избежать конфликтов потоков
    }

    // ВАЖНО: Метод должен быть public, чтобы его можно было вызвать из MainUC
    public async Task LoadData()
    {
        var list = await _db.GetProductsAsync();
        _allProducts = new ObservableCollection<ProductDisplay>(list);
        Products = new ObservableCollection<ProductDisplay>(_allProducts);
        
        if (IsManager) await LoadOrders();
    }

    public async Task LoadOrders()
    {
        var list = await _db.GetOrdersAsync();
        
        // Очищаем текущую коллекцию и добавляем новые элементы
        Orders.Clear();
        foreach (var order in list)
        {
            Orders.Add(order);
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            Products = new ObservableCollection<ProductDisplay>(_allProducts);
        else
        {
            var filtered = _allProducts.Where(p => 
                p.Name.Contains(value, StringComparison.OrdinalIgnoreCase) || 
                p.Manufacturer.Contains(value, StringComparison.OrdinalIgnoreCase));
            Products = new ObservableCollection<ProductDisplay>(filtered);
        }
    }

    public void AddToCart(ProductDisplay? product)
    {
        if (product == null) return;

        var existingItem = Cart.FirstOrDefault(c => c.VariantId == product.VariantId);
        if (existingItem != null)
            existingItem.Quantity++; 
        else
            Cart.Add(new CartItem { 
                VariantId = product.VariantId, 
                Name = product.Name, 
                Price = product.Price, 
                Size = 0, 
                Quantity = 1 
            });
    }

    public async Task CheckoutAsync()
    {
        if (Cart.Count == 0) { Message = "Корзина пуста!"; return; }
        
        try
        {
            Message = "Сохранение...";
            await _db.SaveOrderAsync(Cart.ToList());
            Message = "Заказ успешно оформлен!";
            Cart.Clear();
            
            if (IsManager) await LoadOrders();
        }
        catch (Exception ex)
        {
            Message = $"Ошибка: {ex.Message}";
        }
    }

    public static FuncValueConverter<bool, IBrush> BoolToColorConverter { get; } = 
        new FuncValueConverter<bool, IBrush>(isLowStock => 
            isLowStock ? new SolidColorBrush(Color.Parse("#FF8080")) : Brushes.Transparent);
}