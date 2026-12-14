using DecoratorShop.Api.Models;

namespace DecoratorShop.Api.Services;

public class ProductCatalog
{
    private readonly List<Product> _products = new()
    {
        new(1, "Mechanical Keyboard", 79.99m),
        new(2, "Wireless Mouse", 29.50m),
        new(3, "USB-C Hub", 45.00m),
        new(4, "27\" Monitor", 219.00m),
    };

    public IReadOnlyList<Product> All => _products;
    public Product? Find(int id) => _products.FirstOrDefault(p => p.Id == id);
}
