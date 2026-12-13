using Microsoft.AspNetCore.Mvc;
using MiniWarehouse.Api.Models;
using MiniWarehouse.Api;
using MiniWarehouse.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace MiniWarehouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController: ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context =  context;
    }
    [HttpGet]
    public async Task<IEnumerable<Product>> GetAll()
    {
        return await _context.Products.ToListAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        return product == null ? NotFound() : product;
    }
    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return
            CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product
        );
    }
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Product>> Update(int id, Product product)
    {
        var currentProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (currentProduct == null)
        {
            return NotFound();
        }
        currentProduct.Name = product.Name;
        currentProduct.Price = product.Price;
        await _context.SaveChangesAsync();
        return currentProduct;
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var productToDelete = await _context.Products.FirstOrDefaultAsync(p=>p.Id == id);
        if (productToDelete == null) return NotFound();
        _context.Products.Remove(productToDelete);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}