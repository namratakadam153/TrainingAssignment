using Microsoft.Data.SqlClient;
using System.Data;
using PO.Models;

namespace PO.DAL
{
    public class CategoryDisconnectedOperations
    {
        private readonly string ConnectionString =
            @"Server=DESKTOP-FFS1I6V\SQLEXPRESS;
              Database=AdoDotNetDb;
              Integrated Security=True;
              Encrypt=True;
              Trust Server Certificate=True";

        // 1. GET ALL CATEGORIES
        public DataTable GetAllCategories()
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Categories";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            return dt;
        }

        // 2. INSERT CATEGORY
        public void InsertCategory(Category category)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Categories";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            DataRow row = dt.NewRow();

            row["CategoryName"] = category.CategoryName;
            row["Description"] =
                (object?)category.Description ?? DBNull.Value;
            row["IsActive"] = category.IsActive;
            row["CreatedDate"] = category.CreatedDate;

            dt.Rows.Add(row);

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Category inserted successfully.");
        }

        // 3. UPDATE CATEGORY
        public void UpdateCategory(Category category)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Categories";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dt.PrimaryKey =
                new[] { dt.Columns["CategoryId"]! };

            DataRow? row =
                dt.Rows.Find(category.CategoryId);

            if (row == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            row["CategoryName"] = category.CategoryName;
            row["Description"] =
                (object?)category.Description ?? DBNull.Value;
            row["IsActive"] = category.IsActive;

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Category updated successfully.");
        }

        // 4. DELETE CATEGORY
        public void DeleteCategory(int categoryId)
        {
            using SqlConnection con =
                new SqlConnection(ConnectionString);

            string query = "SELECT * FROM Categories";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dt.PrimaryKey =
                new[] { dt.Columns["CategoryId"]! };

            DataRow? row = dt.Rows.Find(categoryId);

            if (row == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            row.Delete();

            using SqlCommandBuilder builder =
                new SqlCommandBuilder(adapter);

            adapter.Update(dt);

            Console.WriteLine("Category deleted successfully.");
        }
    }
}