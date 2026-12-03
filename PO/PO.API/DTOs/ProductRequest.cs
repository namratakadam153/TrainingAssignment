namespace PO.API.DTOs
{
    public class ProductRequest
    {
        public string ProductName { get; set; }

        public string? Description { get; set; }

        public decimal UnitPrice { get; set; }

        public int UnitsInStock { get; set; }

        public int CategoryId { get; set; }

        public int SupplierId { get; set; }
    }
}