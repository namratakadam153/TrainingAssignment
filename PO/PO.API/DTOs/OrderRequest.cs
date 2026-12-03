
namespace PO.API.DTOs
{
    public class OrderRequest
    {
        public DateTime OrderDate { get; set; }

        public DateTime? ShippedDate { get; set; }

        public decimal TotalAmount { get; set; }

        public int CustomerPersonId { get; set; }

        public int EmployeeId { get; set; }

        public int ShipperId { get; set; }
    }
}
