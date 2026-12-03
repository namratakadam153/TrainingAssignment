
using System.ComponentModel.DataAnnotations;

namespace PO.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string CategoryName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // One Category has many Products
        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
