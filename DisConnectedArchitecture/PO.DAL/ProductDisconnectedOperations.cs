using Microsoft.Data.SqlClient;
using System.Data;
using PO.Models;

namespace PO.DAL
{
    public class ProductDisconnectedOperations
    {
        private readonly string ConnectionString =
            @"Server=DESKTOP-FFS1I6V\SQLEXPRESS;
              Database=AdoDotNetDb;
              Integrated Security=True;
              Encrypt=True;
              Trust Server Certificate=True";

        // 1. GET ALL PRODUCTS
        public DataTable GetAllProducts()
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Products";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            return dt;
        }

        // 2. INSERT PRODUCT
        public void InsertProduct(Product product)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Products";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            DataRow row = dt.NewRow();

            row["ProductName"] = product.ProductName;
            row["CategoryId"] = product.CategoryId;
            row["Price"] = product.Price;
            row["StockQuantity"] = product.StockQuantity;
            row["Description"] =
                (object?)product.Description ?? DBNull.Value;
            row["CreatedDate"] = product.CreatedDate;

            dt.Rows.Add(row);

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Product inserted successfully.");
        }

        // 3. UPDATE PRODUCT
        public void UpdateProduct(Product product)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Products";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dt.PrimaryKey =
                new[] { dt.Columns["ProductId"]! };

            DataRow? row =
                dt.Rows.Find(product.ProductId);

            if (row == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            row["ProductName"] = product.ProductName;
            row["CategoryId"] = product.CategoryId;
            row["Price"] = product.Price;
            row["StockQuantity"] = product.StockQuantity;
            row["Description"] =
                (object?)product.Description ?? DBNull.Value;

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Product updated successfully.");
        }

        // 4. DELETE PRODUCT
        public void DeleteProduct(int productId)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Products";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dt.PrimaryKey =
                new[] { dt.Columns["ProductId"]! };

            DataRow? row = dt.Rows.Find(productId);

            if (row == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            row.Delete();

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Product deleted successfully.");
        }
    }
}