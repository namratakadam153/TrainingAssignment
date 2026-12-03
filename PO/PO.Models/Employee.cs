
using System.ComponentModel.DataAnnotations;

namespace PO.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Designation { get; set; }

        // Self-referencing relationship
        public int? ReportsTo { get; set; }

        public Employee? Manager { get; set; }

        public ICollection<Employee> Subordinates { get; set; }
            = new List<Employee>();

        // One employee can handle many orders
        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
