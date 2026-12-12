using Microsoft.AspNetCore.Mvc;
using MiniWarehouse.Api.Models;
using MiniWarehouse.Api;
namespace MiniWarehouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController: ControllerBase
{
    
    private readonly List<Product> _products;

    public ProductsController(ProductStore productStore)
    {
        _products = productStore.Products;
    }
    [HttpGet]
    public IEnumerable<Product> GetAll()
    {
        return _products;
    }
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product == null ? NotFound() : product;
    }
    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        var maxId = _products.Any()?_products.Max(p => p.Id): 0;
        product.Id = maxId+1;
        _products.Add(product);
        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product
        );
    }
    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(int id, Product product)
    {
        var currentProduct = _products.FirstOrDefault(p => p.Id == id);
        if (currentProduct == null)
        {
            return NotFound();
        }
        currentProduct.Name = product.Name;
        currentProduct.Price = product.Price;
        return currentProduct;
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var productToDelete = _products.FirstOrDefault(p=>p.Id == id);
        if (productToDelete == null) return NotFound();
        _products.Remove(productToDelete);
        return NoContent();
    }
}