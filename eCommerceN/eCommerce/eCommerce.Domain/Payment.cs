
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class Payment
{
    [Key]
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public double Amount { get; set; }

    public string PaymentStatus { get; set; } = "Pending";

    public string? RazorpayOrderId { get; set; }

    public string? RazorpayPaymentId { get; set; }

    public string? RazorpaySignature { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public Order Order { get; set; } = null!;
}
