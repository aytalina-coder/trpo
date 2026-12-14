using System;
using System.Collections.Generic;

namespace obuv.Entities;

public partial class Order
{
    public int OrderId { get; set; }

    public int OrderNumber { get; set; }

    public DateTime OrderDate { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;
}
