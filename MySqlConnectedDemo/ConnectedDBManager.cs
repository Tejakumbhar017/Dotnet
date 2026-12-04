namespace Transflower;
using MySql.Data.MySqlClient;

public   class ConnectedDBManager
{  
    public static void PerformConnectedDBAccess()
    {
        string connectionString = "Server=localhost;Port=3306;Database=product;User=root;Password=password;";
        MySqlConnection connection = new MySqlConnection();
        connection.ConnectionString=connectionString;
        try
        {
            connection.Open();
            Console.WriteLine("Connected to MySQL!");

            string createTableSql = "CREATE TABLE IF NOT EXISTS products (" +"product_id INT AUTO_INCREMENT PRIMARY KEY, " +"product_name VARCHAR(100), " +"description VARCHAR(255), " +"price DECIMAL(10,2), " + "stock INT)";
            MySqlCommand createCommand = new MySqlCommand();
            createCommand.Connection=connection;
            createCommand.CommandText=createTableSql;
            createCommand.ExecuteNonQuery();
            Console.WriteLine("Table Created!");

            string insertSql = "INSERT INTO products (product_name, description, price, stock) VALUES (@product_name, @description, @price, @stock)";
            MySqlCommand insertCommand = new MySqlCommand(insertSql, connection);
            insertCommand.Parameters.AddWithValue("@product_name", "Laptop");
            insertCommand.Parameters.AddWithValue("@description", "Dell Laptop");
            insertCommand.Parameters.AddWithValue("@price", 150000);
            insertCommand.Parameters.AddWithValue("@stock", 24);
            insertCommand.ExecuteNonQuery();
            Console.WriteLine("Data Inserted!");

            string selectSql = "SELECT * FROM products";
            MySqlCommand selectCommand = new MySqlCommand(selectSql, connection);
            MySqlDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["product_id"]}, Name: {reader["product_name"]}, Description: {reader["description"]}, Price: {reader["price"]}, Stock: {reader["stock"]}");
            }
            reader.Close();

            string updateSql = "UPDATE products SET product_name = @product_name WHERE product_id = @id";
            MySqlCommand updateCommand = new MySqlCommand(updateSql, connection);
            updateCommand.Parameters.AddWithValue("@product_name", "HP Laptop");
            updateCommand.Parameters.AddWithValue("@id", 1);
            updateCommand.ExecuteNonQuery();
            Console.WriteLine("Data Updated!");

            string deleteSql = "DELETE FROM products WHERE product_id = @id";
            MySqlCommand deleteCommand = new MySqlCommand(deleteSql, connection);
            deleteCommand.Parameters.AddWithValue("@id", 1);
            deleteCommand.ExecuteNonQuery();
            Console.WriteLine("Data Deleted!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error:{ex.Message}");
        }
        finally
        {
            connection.Close();
            Console.WriteLine("Connection Closed!");
        }
    }
}

    
 