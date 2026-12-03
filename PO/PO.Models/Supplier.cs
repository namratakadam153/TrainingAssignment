
using System.ComponentModel.DataAnnotations;

namespace PO.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string CompanyName { get; set; }

        [Required]
        [StringLength(100)]
        public string ContactName { get; set; }

        [StringLength(100)]
        public string? ContactTitle { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        // One Supplier has many Products
        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
