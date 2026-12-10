using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Database;

public class ShopDbContext : DbContext
{
    public DbSet<ProductModel> Products { get; set; }

    public DbSet<ShopModel> Shops { get; set; }

    public DbSet<CategoryModel> Categories { get; set; }

    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
    {

    }
}
