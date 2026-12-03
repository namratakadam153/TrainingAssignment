
using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.DAL;

public class CategoryCrudOperations
{
    private readonly string _connectionString =
        "Server=DESKTOP-FFS1I6V\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";


    // 1. GET ALL CATEGORIES

    public List<Category> GetAllCategories()
    {
        List<Category> categories = new List<Category>();

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllCategories";

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    Category category = new Category()
                    {
                        CategoryId = Convert.ToInt32(DR["CategoryId"]),
                        CategoryName = Convert.ToString(DR["CategoryName"])!,
                        Description = DR["Description"] == DBNull.Value
                            ? null : Convert.ToString(DR["Description"]),
                        IsActive = Convert.ToBoolean(DR["IsActive"]),
                        CreatedDate = Convert.ToDateTime(DR["CreatedDate"])
                    };

                    categories.Add(category);
                }

                DR.Close();
            }

            CN.Close();
        }

        return categories;
    }


    // 2. GET CATEGORY DETAILS BY ID

    public Category? GetCategoryDetails(int categoryId)
    {
        Category? category = null;

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetCategoryById";

                CMD.Parameters.AddWithValue("@p_CategoryId", categoryId);

                SqlDataReader DR = CMD.ExecuteReader();

                if (DR.Read())
                {
                    category = new Category()
                    {
                        CategoryId = Convert.ToInt32(DR["CategoryId"]),
                        CategoryName = Convert.ToString(DR["CategoryName"])!,
                        Description = DR["Description"] == DBNull.Value
                            ? null : Convert.ToString(DR["Description"]),
                        IsActive = Convert.ToBoolean(DR["IsActive"]),
                        CreatedDate = Convert.ToDateTime(DR["CreatedDate"])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return category;
    }


    // 3. INSERT CATEGORY

    public int InsertCategory(Category category)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertCategory";

                CMD.Parameters.AddWithValue(
                    "@p_CategoryName", category.CategoryName);

                CMD.Parameters.AddWithValue(
                    "@p_Description",
                    (object?)category.Description ?? DBNull.Value);

                // Return newly generated CategoryId
                object? result = CMD.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }

                return 0;
            }
        }
    }


    // 4. UPDATE CATEGORY

    public int UpdateCategory(Category category)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateCategory";

                CMD.Parameters.AddWithValue(
                    "@p_CategoryId", category.CategoryId);

                CMD.Parameters.AddWithValue(
                    "@p_CategoryName", category.CategoryName);

                CMD.Parameters.AddWithValue(
                    "@p_Description",
                    (object?)category.Description ?? DBNull.Value);

                object? result = CMD.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }


    // 5. DELETE CATEGORY

    public int DeleteCategory(int categoryId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteCategory";

                CMD.Parameters.AddWithValue(
                    "@p_CategoryId", categoryId);

                object? result = CMD.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }
}
