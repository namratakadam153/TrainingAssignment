
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class OrderItem
{
    [Key]
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public double UnitPrice { get; set; }

    public int Quantity { get; set; }

    public int Size { get; set; }

    public Order Order { get; set; } = null!;

    public Product Product { get; set; } = null!;
}
