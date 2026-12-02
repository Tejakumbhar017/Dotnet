using System.Data.Common;
using System.Diagnostics;
using System.Dynamic;
using System.Net.Http.Headers;

namespace PortalApp.Models;

public class Catalog 
{
    private List<Product> products = new List<Product>();

    public Catalog()
    {
        this.products.Add(new Product{ Id = 1 ,Title="Gerbera", UnitPrice=4,Stock=99});
        this.products.Add(new Product{ Id = 2,Title="Rose", UnitPrice=5,Stock=55});
        this.products.Add(new Product{ Id = 3 ,Title="Mogra", UnitPrice=6,Stock=100});
    }

    public Product this[int index]{
        get{return products[index];}
        set{products[index] = value;}
    }
}