using DecoratorShop.Api.Models;
using DecoratorShop.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DecoratorShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductCatalog _catalog;
    public ProductsController(ProductCatalog catalog) => _catalog = catalog;

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(_catalog.All);

    [HttpGet("{id:int}")]
    public ActionResult<Product> Get(int id) =>
        _catalog.Find(id) is { } p ? Ok(p) : NotFound();
}
