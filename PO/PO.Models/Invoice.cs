
using System.ComponentModel.DataAnnotations;

namespace PO.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order Order { get; set; }
    }
}
