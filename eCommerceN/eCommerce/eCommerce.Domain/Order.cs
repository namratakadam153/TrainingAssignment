
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    public double TotalAmount { get; set; }

    public string OrderStatus { get; set; } = "Pending";

    public string? RazorpayOrderId { get; set; }

    public Customer Customer { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
