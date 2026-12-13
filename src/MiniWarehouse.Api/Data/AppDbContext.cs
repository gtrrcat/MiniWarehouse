using Microsoft.EntityFrameworkCore;
using MiniWarehouse.Api.Models;

namespace MiniWarehouse.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
