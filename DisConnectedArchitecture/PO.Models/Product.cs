
namespace PO.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; }

        // Used when retrieving product with category name
        public string? CategoryName { get; set; }
    }
}
