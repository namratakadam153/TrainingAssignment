
namespace Banking.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Designation { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal Salary { get; set; }
        public int BranchId { get; set; }
        public bool IsActive { get; set; }

        // Navigation Property
        public Branch Branch { get; set; }
    }
}
