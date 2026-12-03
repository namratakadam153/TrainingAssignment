
using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.DAL;

public class EmployeeCrudOperations
{
    private readonly string _connectionString =
        "Server=DESKTOP-FFS1I6V\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";


    // 1. GET ALL EMPLOYEES

    public List<Employee> GetAllEmployees()
    {
        List<Employee> employees = new List<Employee>();

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllEmployees";

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    Employee employee = new Employee()
                    {
                        EmployeeId = Convert.ToInt32(DR["EmployeeId"]),
                        FirstName = Convert.ToString(DR["FirstName"])!,
                        LastName = Convert.ToString(DR["LastName"])!,
                        Email = Convert.ToString(DR["Email"])!,
                        Phone = DR["Phone"] == DBNull.Value
                            ? null : Convert.ToString(DR["Phone"]),
                        Gender = Convert.ToString(DR["Gender"])!,
                        Salary = Convert.ToDecimal(DR["Salary"]),
                        City = Convert.ToString(DR["City"])!,
                        HireDate = Convert.ToDateTime(DR["HireDate"])
                    };

                    employees.Add(employee);
                }

                DR.Close();
            }

            CN.Close();
        }

        return employees;
    }


    // 2. GET EMPLOYEE DETAILS BY ID

    public Employee? GetEmployeeDetails(int employeeId)
    {
        Employee? employee = null;

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetEmployeeById";

                CMD.Parameters.AddWithValue("@p_EmployeeId", employeeId);

                SqlDataReader DR = CMD.ExecuteReader();

                if (DR.Read())
                {
                    employee = new Employee()
                    {
                        EmployeeId = Convert.ToInt32(DR["EmployeeId"]),
                        FirstName = Convert.ToString(DR["FirstName"])!,
                        LastName = Convert.ToString(DR["LastName"])!,
                        Email = Convert.ToString(DR["Email"])!,
                        Phone = DR["Phone"] == DBNull.Value
                            ? null : Convert.ToString(DR["Phone"]),
                        Gender = Convert.ToString(DR["Gender"])!,
                        Salary = Convert.ToDecimal(DR["Salary"]),
                        City = Convert.ToString(DR["City"])!,
                        HireDate = Convert.ToDateTime(DR["HireDate"])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return employee;
    }


    // 3. INSERT EMPLOYEE

    public int InsertEmployee(Employee employee)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertEmployee";

                CMD.Parameters.AddWithValue("@p_FirstName", employee.FirstName);
                CMD.Parameters.AddWithValue("@p_LastName", employee.LastName);
                CMD.Parameters.AddWithValue("@p_Email", employee.Email);

                CMD.Parameters.AddWithValue("@p_Phone",
                    (object?)employee.Phone ?? DBNull.Value);

                CMD.Parameters.AddWithValue("@p_Gender", employee.Gender);
                CMD.Parameters.AddWithValue("@p_Salary", employee.Salary);
                CMD.Parameters.AddWithValue("@p_City", employee.City);

                // Get newly generated EmployeeId
                object? result = CMD.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }

                return 0;
            }
        }
    }


    // 4. UPDATE EMPLOYEE

    public int UpdateEmployee(Employee employee)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateEmployee";

                CMD.Parameters.AddWithValue("@p_EmployeeId", employee.EmployeeId);
                CMD.Parameters.AddWithValue("@p_FirstName", employee.FirstName);
                CMD.Parameters.AddWithValue("@p_LastName", employee.LastName);
                CMD.Parameters.AddWithValue("@p_Email", employee.Email);

                CMD.Parameters.AddWithValue("@p_Phone",
                    (object?)employee.Phone ?? DBNull.Value);

                CMD.Parameters.AddWithValue("@p_Gender", employee.Gender);
                CMD.Parameters.AddWithValue("@p_Salary", employee.Salary);
                CMD.Parameters.AddWithValue("@p_City", employee.City);

                object? result = CMD.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }


    // 5. DELETE EMPLOYEE

    public int DeleteEmployee(int employeeId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteEmployee";

                CMD.Parameters.AddWithValue("@p_EmployeeId", employeeId);

                object? result = CMD.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }
}
