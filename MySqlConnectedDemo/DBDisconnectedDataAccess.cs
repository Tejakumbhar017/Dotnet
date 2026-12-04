namespace Transflower;
using MySql.Data.MySqlClient;
using System.Data;



public class DBDisconnectedDataAccess
{
    string connectionString = "Server=localhost;Port=3306;Database=product;User=root;Password=password;";

    // 1. SELECT - Read All Products
    public void GetAllProducts()
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                string selectSql = "SELECT * FROM products";
                MySqlDataAdapter da = new MySqlDataAdapter(selectSql, connection);
                DataSet ds = new DataSet();
                da.Fill(ds);

                Console.WriteLine("\nProduct Details:");
                Console.WriteLine("----------------------------");
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Console.WriteLine("Product ID: " + row["product_id"]);
                    Console.WriteLine("Product Name: " + row["product_name"]);
                    Console.WriteLine("Description: " + row["description"]);
                    Console.WriteLine("----------------------------");
                }

                Console.WriteLine("Total Products: " + ds.Tables[0].Rows.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // 2. INSERT - Add Product
    public void InsertProduct(int id, string name, string description)
    {
        
    }

    // 3. UPDATE - Update Product
    public void UpdateProduct(int id, string name, string description)
    {
         
    }

    // 4. DELETE - Delete Product
    public void DeleteProduct(int id)
    {
        
    }
}




    
 