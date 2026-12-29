using Microsoft.EntityFrameworkCore;
using ShopEasy_API.Models;

namespace ShopEasy_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder x)
        {
            x.Entity<Product>().Property(x => x.Price).HasPrecision(18, 2).IsRequired();
            x.Entity<Product>().Property(x => x.Name).HasMaxLength(150).IsRequired();
            x.Entity<Category>().Property(x => x.Name).HasMaxLength(150).IsRequired();
            x.Entity<Order>().Property(x => x.TotalPrice).HasPrecision(18, 2).IsRequired();
            x.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(18, 2).IsRequired();
            x.Entity<User>().HasIndex(x => x.Email).IsUnique();

            x.Entity<Product>().HasOne(x => x.Category).WithMany(x => x.Products).
                HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

            x.Entity<ProductImage>().HasKey(x => new { x.Id, x.ProductId });
            x.Entity<ProductImage>().Property(x => x.Id).UseIdentityColumn();

            x.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Books & Stationaries",
                    CreatedAtUtc = new DateTime(2026, 12, 21, 1, 59, 4, 597, DateTimeKind.Utc)
                },
                new Category
                {
                    Id = 2,
                    Name = "Mobile Assessories",
                    CreatedAtUtc = new DateTime(2026, 12, 21, 1, 59, 4, 597, DateTimeKind.Utc)
                },
                new Category
                {
                    Id = 3,
                    Name = "Mens Wear",
                    CreatedAtUtc = new DateTime(2026, 12, 21, 1, 59, 4, 597, DateTimeKind.Utc)
                }
                );

            x.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "C# Book",
                    Description = "Best Book for .NET Developers",
                    Price = 1800,
                    Stock = 60,
                    CategoryId = 1,
                    CreatedAtUtc = new DateTime(2026, 12, 21, 1, 59, 4, 597, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 2,
                    Name = "Earbuds",
                    Description = "TWS Earbuds",
                    Price = 2999,
                    Stock = 100,
                    CategoryId = 2,
                    CreatedAtUtc = new DateTime(2026, 12, 21, 1, 59, 4, 597, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 3,
                    Name = "Cotton Tshirt",
                    Description = "US POLO",
                    Price = 6999,
                    Stock = 149,
                    CategoryId = 3,
                    CreatedAtUtc = new DateTime(2026, 12, 21, 1, 59, 4, 597, DateTimeKind.Utc)
                }
                );

        }
    }
}
