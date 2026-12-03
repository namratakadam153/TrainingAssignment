
using eCommerce.Dal;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers;

[Area("Carts")]
public class PaymentController : Controller
{
    private readonly ECommerceDbContext _context;
    private readonly RazorpayService _razorpayService;
    private readonly IConfiguration _configuration;

    public PaymentController(
        ECommerceDbContext context,
        RazorpayService razorpayService,
        IConfiguration configuration)
    {
        _context = context;
        _razorpayService = razorpayService;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder()
    {
        int? cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return BadRequest(new { success = false, message = "Your cart is empty." });

        var cart = await _context.Carts
            .Include(c => c.Customer)
            .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.CartId == cartId.Value);

        if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            return BadRequest(new { success = false, message = "Your cart is empty." });

        double total = cart.CartItems.Sum(item =>
            (item.Product.UnitPrice -
             item.Product.UnitPrice * item.Product.Discount / 100.0)
            * item.Quantity);

        if (total <= 0)
            return BadRequest(new { success = false, message = "Invalid order amount." });

        var order = new Order
        {
            CustomerId = cart.CustomerId,
            OrderDate = DateTime.Now,
            TotalAmount = total,
            OrderStatus = "Pending"
        };

        foreach (var item in cart.CartItems)
        {
            double sellingPrice = item.Product.UnitPrice -
                item.Product.UnitPrice * item.Product.Discount / 100.0;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                UnitPrice = sellingPrice,
                Quantity = item.Quantity,
                Size = item.Size
            });
        }

        var payment = new Payment
        {
            Amount = total,
            PaymentStatus = "Pending",
            PaymentMethod = "Razorpay",
            Order = order
        };

        _context.Orders.Add(order);
        _context.Payments.Add(payment);

        await _context.SaveChangesAsync();

        try
        {
            string razorpayOrderId = await _razorpayService.CreateOrderAsync(
                Convert.ToInt32(Math.Round(total * 100,
                    MidpointRounding.AwayFromZero)),
                $"order_{order.OrderId}");

            order.RazorpayOrderId = razorpayOrderId;
            payment.RazorpayOrderId = razorpayOrderId;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                orderId = razorpayOrderId,
                amount = Convert.ToInt32(Math.Round(total * 100,
                    MidpointRounding.AwayFromZero)),
                currency = "INR",
                key = _configuration["Razorpay:KeyId"],
                customerName = cart.Customer.ContactName,
                email = cart.Customer.Email,
                phone = cart.Customer.Phone
            });
        }
        catch
        {
            order.OrderStatus = "Payment Initiation Failed";
            payment.PaymentStatus = "Failed";

            await _context.SaveChangesAsync();

            return StatusCode(500, new
            {
                success = false,
                message = "Unable to initiate payment. Please try again."
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> VerifyPayment(
        string razorpay_order_id,
        string razorpay_payment_id,
        string razorpay_signature)
    {
        if (string.IsNullOrWhiteSpace(razorpay_order_id) ||
            string.IsNullOrWhiteSpace(razorpay_payment_id) ||
            string.IsNullOrWhiteSpace(razorpay_signature))
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid payment details."
            });
        }

        var order = await _context.Orders
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.RazorpayOrderId == razorpay_order_id);

        if (order == null || order.OrderStatus != "Pending")
        {
            return BadRequest(new
            {
                success = false,
                message = "Order not found or already processed."
            });
        }

        int? cartId = HttpContext.Session.GetInt32("CartId");

        var cart = cartId == null
            ? null
            : await _context.Carts.FirstOrDefaultAsync(
                c => c.CartId == cartId.Value);

        if (cart == null || cart.CustomerId != order.CustomerId)
        {
            return BadRequest(new
            {
                success = false,
                message = "Order verification failed."
            });
        }

        bool isValid = _razorpayService.VerifyPaymentSignature(
            razorpay_order_id,
            razorpay_payment_id,
            razorpay_signature);

        if (!isValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Payment signature verification failed."
            });
        }

        var payment = order.Payments.FirstOrDefault();

        if (payment == null || payment.PaymentStatus != "Pending")
        {
            return BadRequest(new
            {
                success = false,
                message = "Payment record not found or already processed."
            });
        }

        // Update order and payment details
        order.OrderStatus = "Paid";

        payment.PaymentStatus = "Success";
        payment.RazorpayPaymentId = razorpay_payment_id;
        payment.RazorpaySignature = razorpay_signature;
        payment.PaymentDate = DateTime.Now;

        // Remove purchased cart items
        var cartItems = _context.CartItems
            .Where(i => i.CartId == cart.CartId);

        _context.CartItems.RemoveRange(cartItems);
        _context.Carts.Remove(cart);

        // Save the successfully paid order ID for invoice access
        HttpContext.Session.SetInt32("LastPaidOrderId", order.OrderId);

        // Clear cart session
        HttpContext.Session.SetInt32("LastPaidOrderId", order.OrderId);
        HttpContext.Session.Remove("CartId");

        await _context.SaveChangesAsync();

        return Json(new
        {
            success = true,
            orderId = order.OrderId,
            message = "Payment successful."
        });
    }
}
