
using PO.DAL;
using PO.Models;

namespace PO.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== ADO.NET CONNECTED ARCHITECTURE ==========");
            Console.WriteLine();


            //// ==========================================
            //// 1. CUSTOMER CRUD OPERATIONS
            //// ==========================================

            //Console.WriteLine("========== CUSTOMER OPERATIONS ==========");

            //CustomerCrudOperations customerCrud = new CustomerCrudOperations();

            //// GET ALL CUSTOMERS
            //Console.WriteLine("\nAll Customers:");

            //var customers = customerCrud.GetAllCustomers();

            //foreach (var customer in customers)
            //{
            //    Console.WriteLine(
            //        $"Id: {customer.CustomerId}, Name: {customer.ContactName}, City: {customer.City}");
            //}

            //// GET CUSTOMER BY ID
            //Console.WriteLine("\nCustomer Details:");

            //var customerDetail = customerCrud.GetCustomerDetails(3);

            //if (customerDetail != null)
            //{
            //    Console.WriteLine(
            //        $"Id: {customerDetail.CustomerId}, Name: {customerDetail.ContactName}, City: {customerDetail.City}");
            //}
            //else
            //{
            //    Console.WriteLine("Customer Not Found!");
            //}


            //// ==========================================
            //// 2. EMPLOYEE CRUD OPERATIONS
            //// ==========================================

            //Console.WriteLine("\n========== EMPLOYEE OPERATIONS ==========");

            //EmployeeCrudOperations employeeCrud = new EmployeeCrudOperations();

            //// GET ALL EMPLOYEES
            //Console.WriteLine("\nAll Employees:");

            //var employees = employeeCrud.GetAllEmployees();

            //foreach (var employee in employees)
            //{
            //    Console.WriteLine(
            //        $"Id: {employee.EmployeeId}, " +
            //        $"Name: {employee.FirstName} {employee.LastName}, " +
            //        $"Email: {employee.Email}, " +
            //        $"Salary: {employee.Salary}, " +
            //        $"City: {employee.City}");
            //}

            //// GET EMPLOYEE BY ID
            //Console.WriteLine("\nEmployee Details:");

            //var employeeDetail = employeeCrud.GetEmployeeDetails(1);

            //if (employeeDetail != null)
            //{
            //    Console.WriteLine(
            //        $"Id: {employeeDetail.EmployeeId}, " +
            //        $"Name: {employeeDetail.FirstName} {employeeDetail.LastName}, " +
            //        $"Salary: {employeeDetail.Salary}");
            //}

            //// INSERT EMPLOYEE
            //Console.WriteLine("\nRegister New Employee:");

            //Employee emp = new Employee()
            //{
            //    FirstName = "Akash",
            //    LastName = "Patil",
            //    Email = "akash@gmail.com",
            //    Phone = "9876500000",
            //    Gender = "Male",
            //    Salary = 35000,
            //    City = "Pune"
            //};

            //int employeeId = employeeCrud.InsertEmployee(emp);

            //if (employeeId > 0)
            //{
            //    Console.WriteLine(
            //        $"Employee Registration Successful! Employee ID: {employeeId}");
            //}
            //else
            //{
            //    Console.WriteLine("Employee Registration Unsuccessful!");
            //}

            //// UPDATE EMPLOYEE
            //Console.WriteLine("\nUpdate Employee:");

            //if (employeeId > 0)
            //{
            //    Employee updateEmp = new Employee()
            //    {
            //        EmployeeId = employeeId,
            //        FirstName = "Akash",
            //        LastName = "Patil",
            //        Email = "akash@gmail.com",
            //        Phone = "9876500000",
            //        Gender = "Male",
            //        Salary = 40000,
            //        City = "Mumbai"
            //    };

            //    int updateResult = employeeCrud.UpdateEmployee(updateEmp);

            //    Console.WriteLine(
            //        updateResult > 0 ? "Employee Updated Successfully!" : "Employee Not Updated!");
            //}

            //// DELETE EMPLOYEE
            //Console.WriteLine("\nDelete Employee:");

            //if (employeeId > 0)
            //{
            //    int deleteResult = employeeCrud.DeleteEmployee(employeeId);

            //    Console.WriteLine(
            //        deleteResult > 0 ? "Employee Deleted Successfully!" : "Employee Not Deleted!");
            //}


            // ==========================================
            // 3. CATEGORY CRUD OPERATIONS
            // ==========================================

            //Console.WriteLine("\n========== CATEGORY OPERATIONS ==========");

            //CategoryCrudOperations categoryCrud = new CategoryCrudOperations();

            //// GET ALL CATEGORIES
            //Console.WriteLine("\nAll Categories:");

            //var categories = categoryCrud.GetAllCategories();

            //foreach (var category in categories)
            //{
            //    Console.WriteLine(
            //        $"Id: {category.CategoryId}, " +
            //        $"Name: {category.CategoryName}, " +
            //        $"Description: {category.Description}, " +
            //        $"Active: {category.IsActive}");
            //}

            //// GET CATEGORY BY ID
            //Console.WriteLine("\nCategory Details:");

            //var categoryDetail = categoryCrud.GetCategoryDetails(1);

            //if (categoryDetail != null)
            //{
            //    Console.WriteLine(
            //        $"Id: {categoryDetail.CategoryId}, Name: {categoryDetail.CategoryName}");
            //}

            //// INSERT CATEGORY
            //Console.WriteLine("\nInsert New Category:");

            //Category cat = new Category()
            //{
            //    CategoryName = "Test Accessories 06",
            //    Description = "Testing category",
            //    IsActive = true
            //};

            //int categoryId = categoryCrud.InsertCategory(cat);

            //if (categoryId > 0)
            //{
            //    Console.WriteLine(
            //        $"Category Inserted Successfully! Category ID: {categoryId}");
            //}

            //// UPDATE CATEGORY

            //Console.WriteLine("\nUpdate Category:");

            //if (categoryId > 0)
            //{
            //    Category updateCat = new Category()
            //    {
            //        CategoryId = categoryId,
            //        CategoryName = "Computer Accessories 06",
            //        Description = "Computer and laptop accessories",
            //        IsActive = true
            //    };

            //    int updateResult = categoryCrud.UpdateCategory(updateCat);

            //    Console.WriteLine(
            //        updateResult > 0 ? "Category Updated Successfully!" : "Category Not Updated!");
            //}


            //// ==========================================
            //// 4. PRODUCT CRUD OPERATIONS
            //// ==========================================

            Console.WriteLine("\n========== PRODUCT OPERATIONS ==========");

            ProductCrudOperations productCrud = new ProductCrudOperations();

            // GET ALL PRODUCTS
            Console.WriteLine("\nAll Products:");

            var products = productCrud.GetAllProducts();

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"Id: {product.ProductId}, " +
                    $"Name: {product.ProductName}, " +
                    $"Category: {product.CategoryName}, " +
                    $"Price: {product.Price}, " +
                    $"Stock: {product.StockQuantity}");
            }

            //// GET PRODUCT BY ID
            Console.WriteLine("\nProduct Details:");

            var productDetail = productCrud.GetProductDetails(1);

            if (productDetail != null)
            {
                Console.WriteLine(
                    $"Id: {productDetail.ProductId}, " +
                    $"Name: {productDetail.ProductName}, " +
                    $"Category: {productDetail.CategoryName}, " +
                    $"Price: {productDetail.Price}");
            }

            //// INSERT PRODUCT

            Console.WriteLine("\nInsert New Product:");

            // Use an existing CategoryId
            int existingCategoryId = 1;

            Product prod = new Product()
            {
                ProductName = "Wireless Mouse Test 01",
                CategoryId = existingCategoryId,
                Price = 1200,
                StockQuantity = 25,
                Description = "Wireless computer mouse"
            };

            int productId = productCrud.InsertProduct(prod);

            if (productId > 0)
            {
                Console.WriteLine(
                    $"Product Inserted Successfully! Product ID: {productId}");

                // UPDATE PRODUCT
                Console.WriteLine("\nUpdate Product:");

                Product updateProd = new Product()
                {
                    ProductId = productId,
                    ProductName = "Bluetooth Mouse Test 01",
                    CategoryId = existingCategoryId,
                    Price = 1500,
                    StockQuantity = 30,
                    Description = "Bluetooth wireless mouse"
                };

                int updateResult = productCrud.UpdateProduct(updateProd);

                Console.WriteLine(
                    updateResult > 0
                    ? "Product Updated Successfully!"
                    : "Product Not Updated!");

                // DISPLAY UPDATED PRODUCT
                Console.WriteLine("\nAfter Update:");

                var updatedProduct = productCrud.GetProductDetails(productId);

                if (updatedProduct != null)
                {
                    Console.WriteLine(
                        $"Id: {updatedProduct.ProductId}, " +
                        $"Name: {updatedProduct.ProductName}, " +
                        $"Category: {updatedProduct.CategoryName}, " +
                        $"Price: {updatedProduct.Price}, " +
                        $"Stock: {updatedProduct.StockQuantity}");
                }
            }

            Console.WriteLine("\n========== PROGRAM COMPLETED ==========");

            Console.ReadLine();
        }
    }
        }
    
    
