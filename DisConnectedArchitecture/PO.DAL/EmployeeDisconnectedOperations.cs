using Microsoft.Data.SqlClient;
using System.Data;
using PO.Models;

namespace PO.DAL
{
    public class EmployeeDisconnectedOperations
    {
        private readonly string ConnectionString =
            @"Server=DESKTOP-FFS1I6V\SQLEXPRESS;
              Database=AdoDotNetDb;
              Integrated Security=True;
              Encrypt=True;
              Trust Server Certificate=True";

        // 1. GET ALL EMPLOYEES
        public DataTable GetAllEmployees()
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Employees";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            return dt;
        }

        // 2. INSERT EMPLOYEE
        public void InsertEmployee(Employee employee)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Employees";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            DataRow row = dt.NewRow();

            row["FirstName"] = employee.FirstName;
            row["LastName"] = employee.LastName;
            row["Email"] = employee.Email;
            row["Phone"] =
                (object?)employee.Phone ?? DBNull.Value;
            row["Gender"] = employee.Gender;
            row["Salary"] = employee.Salary;
            row["City"] =
                (object?)employee.City ?? DBNull.Value;
            row["HireDate"] = employee.HireDate;

            dt.Rows.Add(row);

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Employee inserted successfully.");
        }

        // 3. UPDATE EMPLOYEE
        public void UpdateEmployee(Employee employee)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Employees";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dt.PrimaryKey =
                new[] { dt.Columns["EmployeeId"]! };

            DataRow? row =
                dt.Rows.Find(employee.EmployeeId);

            if (row == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            row["FirstName"] = employee.FirstName;
            row["LastName"] = employee.LastName;
            row["Email"] = employee.Email;
            row["Phone"] =
                (object?)employee.Phone ?? DBNull.Value;
            row["Gender"] = employee.Gender;
            row["Salary"] = employee.Salary;
            row["City"] =
                (object?)employee.City ?? DBNull.Value;

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Employee updated successfully.");
        }

        // 4. DELETE EMPLOYEE
        public void DeleteEmployee(int employeeId)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Employees";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dt.PrimaryKey =
                new[] { dt.Columns["EmployeeId"]! };

            DataRow? row = dt.Rows.Find(employeeId);

            if (row == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            row.Delete();

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Employee deleted successfully.");
        }
    }
}