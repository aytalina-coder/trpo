using System;
using System.Collections.Generic;

namespace obuv.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public string? Article { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Composition { get; set; }

    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }

    public int SubcategoryId { get; set; }

    public int ManufacturerId { get; set; }

    public decimal Price { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    public virtual Subcategory Subcategory { get; set; } = null!;
}
