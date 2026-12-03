
using System.ComponentModel.DataAnnotations;

namespace PO.Models
{
    public class Shipper
    {
        [Key]
        public int ShipperId { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string CompanyName { get; set; }

        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        // One shipper can deliver many orders
        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
