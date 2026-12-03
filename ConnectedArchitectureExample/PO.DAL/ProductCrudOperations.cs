
using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.DAL;

public class ProductCrudOperations
{
    private readonly string _connectionString =
        "Server=DESKTOP-FFS1I6V\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";


    // 1. GET ALL PRODUCTS WITH CATEGORY NAME

    public List<Product> GetAllProducts()
    {
        List<Product> products = new List<Product>();

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllProducts";

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    Product product = new Product()
                    {
                        ProductId = Convert.ToInt32(DR["ProductId"]),
                        ProductName = Convert.ToString(DR["ProductName"])!,
                        CategoryId = Convert.ToInt32(DR["CategoryId"]),
                        CategoryName = Convert.ToString(DR["CategoryName"])!,
                        Price = Convert.ToDecimal(DR["Price"]),
                        StockQuantity = Convert.ToInt32(DR["StockQuantity"]),
                        Description = DR["Description"] == DBNull.Value
                            ? null : Convert.ToString(DR["Description"]),
                        CreatedDate = Convert.ToDateTime(DR["CreatedDate"])
                    };

                    products.Add(product);
                }

                DR.Close();
            }

            CN.Close();
        }

        return products;
    }


    // 2. GET PRODUCT DETAILS BY ID

    public Product? GetProductDetails(int productId)
    {
        Product? product = null;

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetProductById";

                CMD.Parameters.AddWithValue("@p_ProductId", productId);

                SqlDataReader DR = CMD.ExecuteReader();

                if (DR.Read())
                {
                    product = new Product()
                    {
                        ProductId = Convert.ToInt32(DR["ProductId"]),
                        ProductName = Convert.ToString(DR["ProductName"])!,
                        CategoryId = Convert.ToInt32(DR["CategoryId"]),
                        CategoryName = Convert.ToString(DR["CategoryName"])!,
                        Price = Convert.ToDecimal(DR["Price"]),
                        StockQuantity = Convert.ToInt32(DR["StockQuantity"]),
                        Description = DR["Description"] == DBNull.Value
                            ? null : Convert.ToString(DR["Description"]),
                        CreatedDate = Convert.ToDateTime(DR["CreatedDate"])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return product;
    }


    // 3. INSERT PRODUCT

    public int InsertProduct(Product product)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertProduct";

                CMD.Parameters.AddWithValue(
                    "@p_ProductName", product.ProductName);

                CMD.Parameters.AddWithValue(
                    "@p_CategoryId", product.CategoryId);

                CMD.Parameters.AddWithValue(
                    "@p_Price", product.Price);

                CMD.Parameters.AddWithValue(
                    "@p_StockQuantity", product.StockQuantity);

                CMD.Parameters.AddWithValue(
                    "@p_Description",
                    (object?)product.Description ?? DBNull.Value);

                // Return newly generated ProductId

                object? result = CMD.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }

                return 0;
            }
        }
    }


    // 4. UPDATE PRODUCT

    public int UpdateProduct(Product product)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateProduct";

                CMD.Parameters.AddWithValue(
                    "@p_ProductId", product.ProductId);

                CMD.Parameters.AddWithValue(
                    "@p_ProductName", product.ProductName);

                CMD.Parameters.AddWithValue(
                    "@p_CategoryId", product.CategoryId);

                CMD.Parameters.AddWithValue(
                    "@p_Price", product.Price);

                CMD.Parameters.AddWithValue(
                    "@p_StockQuantity", product.StockQuantity);

                CMD.Parameters.AddWithValue(
                    "@p_Description",
                    (object?)product.Description ?? DBNull.Value);

                object? result = CMD.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }


    // 5. DELETE PRODUCT

    public int DeleteProduct(int productId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteProduct";

                CMD.Parameters.AddWithValue(
                    "@p_ProductId", productId);

                object? result = CMD.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }
    }
}
