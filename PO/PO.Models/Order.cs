
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        public DateTime? ShippedDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999)]
        public decimal TotalAmount { get; set; }

        // Foreign key to Customer
        [Required]
        public int CustomerPersonId { get; set; }

        public Customer Customer { get; set; }

        // Foreign key to Employee
        [Required]
        public int EmployeeId { get; set; }

        public Employee Employee { get; set; }

        // Foreign key to Shipper
        [Required]
        public int ShipperId { get; set; }

        public Shipper Shipper { get; set; }

        // One Order has many OrderDetails
        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();

        // One Order has one Invoice (optional)
        public Invoice? Invoice { get; set; }
    }
}
