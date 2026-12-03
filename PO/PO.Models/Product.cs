
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string ProductName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 999999999)]
        public decimal UnitPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int UnitsInStock { get; set; }

        // Foreign key to Category
        [Required]
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        // Foreign key to Supplier
        [Required]
        public int SupplierId { get; set; }

        public Supplier Supplier { get; set; }

        // Product can appear in many order details
        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}
