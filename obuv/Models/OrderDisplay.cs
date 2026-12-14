using System;

namespace obuv.Models;

public class OrderDisplay
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalSum { get; set; }
}