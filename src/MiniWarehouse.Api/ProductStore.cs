using MiniWarehouse.Api.Models;

namespace MiniWarehouse.Api;

public class ProductStore
{
    public readonly List<Product> Products = new()
    {
        new Product
        {
            Name = "Keyboard",
            Id = 1,
            Price = 3500m,
        },
        new Product
        {
            Name = "Mouse",
            Id = 2,
            Price = 1500m,
        },
        new Product
        {
            Name = "Monitor",
            Id = 3,
            Price = 12000m,
        }
    };
    
}