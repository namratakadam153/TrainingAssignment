
namespace PO.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string Gender { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public string City { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }
    }
}
