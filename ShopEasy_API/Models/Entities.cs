using System.ComponentModel.DataAnnotations;

namespace ShopEasy_API.Models
{
    public class BaseEntity
    {
        public bool IsDeleted { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }

    }

    public class Category : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<Product> Products { get; set; }
    }

    public class Product : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }

    public class User : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = "Customer";
    }

    public class CartItem : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public Product? Product { get; set; }
    }

    public class Order : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int Status { get; set; } = 1; //1 -> Pending, 2-> Dispatch , 3-> Shipped, 4 -> Delivered , 5 -> Cancelled
        public string ShipAddress { get; set; }
        public User? User { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }

    public class OrderItem : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

    public class ProductImage : BaseEntity
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ImageName { get; set; }
    }
}
