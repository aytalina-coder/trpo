using CommunityToolkit.Mvvm.ComponentModel;

namespace obuv.Models;

public partial class CartItem : ObservableObject
{
    public int VariantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Size { get; set; }
    
    [ObservableProperty] private int _quantity = 1;

    public decimal Total => Price * Quantity;
}
