
using Microsoft.EntityFrameworkCore;
using Machine_Test.Models;

namespace Machine_Test.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Electronics" },
                new Category { CategoryId = 2, CategoryName = "Clothing" },
                new Category { CategoryId = 3, CategoryName = "Books" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Laptop", CategoryId = 1 },
                new Product { ProductId = 2, ProductName = "Smartphone", CategoryId = 1 },
                new Product { ProductId = 3, ProductName = "T-Shirt", CategoryId = 2 },
                new Product { ProductId = 4, ProductName = "Novel", CategoryId = 3 },
                new Product { ProductId = 5, ProductName = "Jeans", CategoryId = 2 }
            );
        }
    }
}
