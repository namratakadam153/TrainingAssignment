
using PO.DAL;
using PO.Models;
using System.Data;

namespace PO.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeDisconnectedOperations employeeDal =
                new EmployeeDisconnectedOperations();

            CategoryDisconnectedOperations categoryDal =
                new CategoryDisconnectedOperations();

            ProductDisconnectedOperations productDal =
                new ProductDisconnectedOperations();

            while (true)
            {
                Console.WriteLine("\n========== DISCONNECTED ARCHITECTURE ==========");
                Console.WriteLine("1. Employee Operations");
                Console.WriteLine("2. Category Operations");
                Console.WriteLine("3. Product Operations");
                Console.WriteLine("0. Exit");

                Console.Write("\nEnter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        EmployeeMenu(employeeDal);
                        break;

                    case 2:
                        CategoryMenu(categoryDal);
                        break;

                    case 3:
                        ProductMenu(productDal);
                        break;

                    case 0:
                        Console.WriteLine("Application closed.");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ==========================================
        // EMPLOYEE OPERATIONS
        // ==========================================

        static void EmployeeMenu(EmployeeDisconnectedOperations dal)
        {
            while (true)
            {
                Console.WriteLine("\n========== EMPLOYEE OPERATIONS ==========");
                Console.WriteLine("1. Display Employees");
                Console.WriteLine("2. Insert Employee");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("\nEnter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        PrintTable(dal.GetAllEmployees());
                        break;

                    case 2:
                        Employee emp = new Employee();

                        Console.Write("First Name: ");
                        emp.FirstName = Console.ReadLine()!;

                        Console.Write("Last Name: ");
                        emp.LastName = Console.ReadLine()!;

                        Console.Write("Email: ");
                        emp.Email = Console.ReadLine()!;

                        Console.Write("Phone: ");
                        emp.Phone = Console.ReadLine()!;

                        Console.Write("Gender: ");
                        emp.Gender = Console.ReadLine()!;

                        Console.Write("Salary: ");
                        emp.Salary = Convert.ToDecimal(Console.ReadLine());

                        Console.Write("City: ");
                        emp.City = Console.ReadLine()!;

                        emp.HireDate = DateTime.Today;

                        dal.InsertEmployee(emp);
                        break;

                    case 3:
                        Employee updateEmp = new Employee();

                        Console.Write("Employee ID: ");
                        updateEmp.EmployeeId =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("First Name: ");
                        updateEmp.FirstName = Console.ReadLine()!;

                        Console.Write("Last Name: ");
                        updateEmp.LastName = Console.ReadLine()!;

                        Console.Write("Email: ");
                        updateEmp.Email = Console.ReadLine()!;

                        Console.Write("Phone: ");
                        updateEmp.Phone = Console.ReadLine()!;

                        Console.Write("Gender: ");
                        updateEmp.Gender = Console.ReadLine()!;

                        Console.Write("Salary: ");
                        updateEmp.Salary =
                            Convert.ToDecimal(Console.ReadLine());

                        Console.Write("City: ");
                        updateEmp.City = Console.ReadLine()!;

                        dal.UpdateEmployee(updateEmp);
                        break;

                    case 4:
                        Console.Write("Employee ID: ");
                        int empId =
                            Convert.ToInt32(Console.ReadLine());

                        dal.DeleteEmployee(empId);
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ==========================================
        // CATEGORY OPERATIONS
        // ==========================================

        static void CategoryMenu(CategoryDisconnectedOperations dal)
        {
            while (true)
            {
                Console.WriteLine("\n========== CATEGORY OPERATIONS ==========");
                Console.WriteLine("1. Display Categories");
                Console.WriteLine("2. Insert Category");
                Console.WriteLine("3. Update Category");
                Console.WriteLine("4. Delete Category");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("\nEnter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        PrintTable(dal.GetAllCategories());
                        break;

                    case 2:
                        Category category = new Category();

                        Console.Write("Category Name: ");
                        category.CategoryName = Console.ReadLine()!;

                        Console.Write("Description: ");
                        category.Description = Console.ReadLine()!;

                        category.IsActive = true;
                        category.CreatedDate = DateTime.Now;

                        dal.InsertCategory(category);
                        break;

                    case 3:
                        Category updateCategory = new Category();

                        Console.Write("Category ID: ");
                        updateCategory.CategoryId =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Category Name: ");
                        updateCategory.CategoryName = Console.ReadLine()!;

                        Console.Write("Description: ");
                        updateCategory.Description = Console.ReadLine()!;

                        updateCategory.IsActive = true;

                        dal.UpdateCategory(updateCategory);
                        break;

                    case 4:
                        Console.Write("Category ID: ");
                        int categoryId =
                            Convert.ToInt32(Console.ReadLine());

                        dal.DeleteCategory(categoryId);
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ==========================================
        // PRODUCT OPERATIONS
        // ==========================================

        static void ProductMenu(ProductDisconnectedOperations dal)
        {
            while (true)
            {
                Console.WriteLine("\n========== PRODUCT OPERATIONS ==========");
                Console.WriteLine("1. Display Products");
                Console.WriteLine("2. Insert Product");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("\nEnter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        PrintTable(dal.GetAllProducts());
                        break;

                    case 2:
                        Product product = new Product();

                        Console.Write("Product Name: ");
                        product.ProductName = Console.ReadLine()!;

                        Console.Write("Category ID: ");
                        product.CategoryId =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Price: ");
                        product.Price =
                            Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Stock Quantity: ");
                        product.StockQuantity =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Description: ");
                        product.Description = Console.ReadLine()!;

                        product.CreatedDate = DateTime.Now;

                        dal.InsertProduct(product);
                        break;

                    case 3:
                        Product updateProduct = new Product();

                        Console.Write("Product ID: ");
                        updateProduct.ProductId =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Product Name: ");
                        updateProduct.ProductName = Console.ReadLine()!;

                        Console.Write("Category ID: ");
                        updateProduct.CategoryId =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Price: ");
                        updateProduct.Price =
                            Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Stock Quantity: ");
                        updateProduct.StockQuantity =
                            Convert.ToInt32(Console.ReadLine());

                        Console.Write("Description: ");
                        updateProduct.Description = Console.ReadLine()!;

                        dal.UpdateProduct(updateProduct);
                        break;

                    case 4:
                        Console.Write("Product ID: ");
                        int productId =
                            Convert.ToInt32(Console.ReadLine());

                        dal.DeleteProduct(productId);
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ==========================================
        // COMMON METHOD TO DISPLAY DATATABLE
        // ==========================================

        static void PrintTable(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            foreach (DataColumn column in dt.Columns)
            {
                Console.Write($"{column.ColumnName,-20}");
            }

            Console.WriteLine();

            Console.WriteLine(new string('-', 120));

            foreach (DataRow row in dt.Rows)
            {
                foreach (var value in row.ItemArray)
                {
                    Console.Write($"{value,-20}");
                }

                Console.WriteLine();
            }
        }
    }
}
