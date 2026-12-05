using System;
using System.Data;
using MySql.Data.MySqlClient;
namespace DisconnectedDemo;

public class ProductRepository
{

    private  string connectionString = "Server=localhost;Port=3306;Database=Product_db;User=root;Password=pass;";

    private MySqlDataAdapter GetDataAdapter (MySqlConnection connection)
    {
        var selectCommand = new MySqlCommand(" SELECT * FROM Products",connection);
        var adapter = new MySqlDataAdapter(selectCommand);
        new MySqlCommandBuilder(adapter);

        return adapter;
    }

    public DataTable GetAllProducts()
    {
            using var connection = new MySqlConnection(connectionString);
            var adapter = GetDataAdapter(connection);

            var table = new DataTable();
            adapter.Fill(table); // Brings all records into memory

            return table;
    }

    public void InsertProduct(Product product)
    {
        using var connection = new MySqlConnection(connectionString);
        var adapter = GetDataAdapter(connection);

        var table = new DataTable();
        adapter.Fill(table); // Load existing data

        var newRow = table.NewRow();
        newRow["Name"] = product.Name;
        newRow["Price"] = product.Price;
        table.Rows.Add(newRow); // Add to memory

        adapter.Update(table); // Sync with DB
    }


    public void UpdateProduct(Product product)
    {
        using var connection = new MySqlConnection(connectionString);
        var adapter = GetDataAdapter(connection);

        var table = new DataTable();
        adapter.Fill(table);

        var rows = table.Select($"Id = {product.Id}");
        if (rows.Length > 0)
        {
            rows[0]["Name"] = product.Name;
            rows[0]["Price"] = product.Price;
            adapter.Update(table);
        }
    }

        public void DeleteProduct(int productId)
    {
        using var connection = new MySqlConnection(connectionString);
        var adapter = GetDataAdapter(connection);

        var table = new DataTable();
        adapter.Fill(table);

        var rows = table.Select($"Id = {productId}");
        if (rows.Length > 0)
        {
            rows[0].Delete();
            adapter.Update(table);
        }
    }
}
