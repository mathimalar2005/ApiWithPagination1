using ApiWithPagination.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiWithPagination.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<Sale> Sales => Set<Sale>();      // ← add பண்ணு

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("numeric(18,2)");

        modelBuilder.Entity<Purchase>()
            .Property(p => p.UnitCost)
            .HasColumnType("numeric(18,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.UnitPrice)
            .HasColumnType("numeric(18,2)");

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Clothing" },
            new Category { Id = 3, Name = "Books" }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 999.99m, Stock = 0, CategoryId = 1 },
            new Product { Id = 2, Name = "T-Shirt", Price = 19.99m, Stock = 0, CategoryId = 2 },
            new Product { Id = 3, Name = "C# Deep Dive", Price = 39.99m, Stock = 0, CategoryId = 3 },
            new Product { Id = 4, Name = "Headphones", Price = 149.99m, Stock = 0, CategoryId = 1 }
        );
    }
}