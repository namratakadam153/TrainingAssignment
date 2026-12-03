
namespace eCommerce.Mvc.UI.Models;

public class CartPageVm
{
    public int CartId { get; set; }

    public List<CartLineVm> Items { get; set; } = new();

    public int TotalItems => Items.Sum(x => x.Quantity);

    public double SubTotal => Items.Sum(x => x.LineTotal);
}

public class CartLineVm
{
    public int CartItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? Picture { get; set; }

    public double UnitPrice { get; set; }

    public int Discount { get; set; }

    public int Quantity { get; set; }

    public int Size { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public double SellingPrice =>
        UnitPrice - (UnitPrice * Discount / 100);

    public double LineTotal =>
        SellingPrice * Quantity;
}
