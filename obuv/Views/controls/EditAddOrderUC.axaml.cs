using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.Data;
using obuv.Models;

namespace obuv.Views.Controls;

public partial class EditAddOrderUC : UserControl
{
    private readonly DatabaseService _db;
    private OrderDisplay? _order;

    public EditAddOrderUC()
    {
        InitializeComponent();
        _db = new DatabaseService("DataSource=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root");
    }

    public EditAddOrderUC(OrderDisplay order) : this()
    {
        _order = order;
    }

    // Если в XAML у вас есть кнопка "Сохранить" с Click="OkButton_OnClick", 
    // то этот метод ДОЛЖЕН быть здесь:
    private void OkButton_OnClick(object? sender, RoutedEventArgs e)
    {
        // Логика сохранения
        App.MainWindow.OpenPage(new OrderUC(), "Заказы");
    }
}