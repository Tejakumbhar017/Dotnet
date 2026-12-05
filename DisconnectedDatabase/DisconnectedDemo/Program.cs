using System;
using System.Data;
using DisconnectedDemo;
class Program
{
    static void Main(string[] args)
    {
        ProductRepository repo = new ProductRepository();

        // INSERT
        Product product = new Product();
        product.Name = "i phone";
        product.Price = 90000;

        repo.InsertProduct(product);

        Console.WriteLine("Product inserted!");

        // GET ALL
        DataTable products = repo.GetAllProducts();

        foreach (DataRow row in products.Rows)
        {
            Console.WriteLine(
                $"{row["Id"]} - {row["Name"]} - ₹{row["Price"]}"
            );
        }

        // UPDATE
        //Product updateProduct = new Product();
        //updateProduct.Id = 1;
        //updateProduct.Name = "Ergonomic Mouse";
        //updateProduct.Price = 1099.00m;

        //repo.UpdateProduct(updateProduct);

        //Console.WriteLine("Product updated!");

        // DELETE
        //repo.DeleteProduct(1);

        //Console.WriteLine("Product deleted!");
    }
}