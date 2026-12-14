using Avalonia.Media.Imaging;
using System;
using System.IO;

namespace obuv.Models;

public class ProductDisplay
{
    public int ProductId { get; set; } 
    public int VariantId { get; set; } 
    
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string SizesDisplay { get; set; } = string.Empty; 
    public int StockQty { get; set; } 
    public string ImagePath { get; set; } = string.Empty;

    public bool IsLowStock => StockQty <= 3; 

    public Bitmap? ImageSource
    {
        get
        {
            if (string.IsNullOrEmpty(ImagePath)) return null;
            try
            {
                // Ищем картинку строго в папке Assets, которая теперь всегда копируется рядом с программой
                var fullPath = Path.Combine(AppContext.BaseDirectory, "Assets", ImagePath);
                
                if (File.Exists(fullPath))
                {
                    return new Bitmap(fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки картинки ({ImagePath}): {ex.Message}");
            }
            return null;
        }
    }
}