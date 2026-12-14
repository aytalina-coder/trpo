using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using obuv.Data;
using obuv.Models;
using System;
using System.Globalization;
using System.IO;

namespace obuv.Views.Controls;

public partial class EditAddProductUC : UserControl
{
    private readonly DatabaseService _db;
    private readonly ProductDisplay? _product;
    private string? _tempImagePath;

    // Конструктор для ДОБАВЛЕНИЯ
    public EditAddProductUC()
    {
        InitializeComponent();
        _db = new DatabaseService("DataSource=127.0.0.1;Port=3306;Database=shoe_store;Uid=root;Pwd=root");
        TitleTextBlock.Text = "Добавление товара";
        this.Loaded += EditAddProductUC_Loaded;
    }

    // Конструктор для РЕДАКТИРОВАНИЯ
    public EditAddProductUC(ProductDisplay product) : this()
    {
        _product = product;
        TitleTextBlock.Text = "Редактирование товара";
        
        NameTextBox.Text = product.Name;
        PriceTextBox.Text = product.Price.ToString(CultureInfo.InvariantCulture);
        
        if (!string.IsNullOrEmpty(product.ImagePath))
        {
            var fullPath = Path.Combine(AppContext.BaseDirectory, "Assets", product.ImagePath);
            if (File.Exists(fullPath))
            {
                ProductImage.Source = new Bitmap(fullPath);
                DeleteImageButton.IsVisible = true;
            }
        }

        // Подгружаем текущий размер и остаток из БД
        this.Loaded += async (s, e) =>
        {
            var (size, stock) = await _db.GetProductVariantAsync(product.ProductId);
            SizeTextBox.Text = size.ToString(CultureInfo.InvariantCulture);
            StockTextBox.Text = stock.ToString();
        };
    }

    private async void EditAddProductUC_Loaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            var categories = await _db.GetCategoriesAsync();
            var manufacturers = await _db.GetManufacturersAsync();

            CategoryComboBox.ItemsSource = categories;
            ManufacturerComboBox.ItemsSource = manufacturers;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ОШИБКА ЗАГРУЗКИ СПИСКОВ: {ex.Message}");
        }
    }

    private async void LoadImageButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
        });

        if (files.Count == 0) return;
        var file = files[0];

        using var stream = await file.OpenReadAsync();
        ProductImage.Source = new Bitmap(stream);
        _tempImagePath = file.Path.LocalPath;
        DeleteImageButton.IsVisible = true;
    }

    private void DeleteImageButton_OnClick(object? sender, RoutedEventArgs e)
    {
        ProductImage.Source = null;
        _tempImagePath = null;
        DeleteImageButton.IsVisible = false;
    }

    private async void OkButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(PriceTextBox.Text))
        {
            TitleTextBlock.Text = "Заполните Наименование и Цену!";
            return;
        }

        try
        {
            // 1. Копируем картинку в папку Assets (если выбрана новая)
            string imageName = _product?.ImagePath ?? "";
            if (!string.IsNullOrEmpty(_tempImagePath))
            {
                string assetsDir = Path.Combine(AppContext.BaseDirectory, "Assets");
                if (!Directory.Exists(assetsDir)) Directory.CreateDirectory(assetsDir);
                
                imageName = Guid.NewGuid().ToString() + Path.GetExtension(_tempImagePath);
                string newPath = Path.Combine(assetsDir, imageName);
                File.Copy(_tempImagePath, newPath, true);
            }

            // 2. Заполняем модель (с правильным парсингом чисел)
            var product = _product ?? new ProductDisplay();
            product.Name = NameTextBox.Text;
            
            // Меняем запятую на точку для цены
            string priceText = PriceTextBox.Text.Replace(',', '.');
            product.Price = decimal.Parse(priceText, CultureInfo.InvariantCulture);

            product.Category = CategoryComboBox.SelectedItem?.ToString() ?? "";
            product.Manufacturer = ManufacturerComboBox.SelectedItem?.ToString() ?? "";
            product.ImagePath = imageName;

            // 3. Берем размер и остаток (с правильным парсингом)
            decimal size = 40.0m; 
            int stock = 0;
            
            // Меняем запятую на точку для размера
            string sizeText = SizeTextBox.Text?.Replace(',', '.') ?? "";
            decimal.TryParse(sizeText, NumberStyles.Any, CultureInfo.InvariantCulture, out size);
            
            int.TryParse(StockTextBox.Text, out stock);

            // 4. Сохраняем в БД
            await _db.SaveProductAsync(product, _product != null, size, stock);

            // 5. Возвращаемся в каталог
            App.MainWindow.OpenPage(new MainUC(), "Список товаров");
        }
        catch (Exception ex)
        {
            TitleTextBlock.Text = $"Ошибка: {ex.Message}";
        }
    }
}