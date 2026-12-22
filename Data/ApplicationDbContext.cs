
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AMTechElectronics.Models;

namespace AMTechElectronics.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<Cart> Carts { get; set; }

public DbSet<CartItem> CartItems { get; set; }
public DbSet<Order> Orders { get; set; }
public DbSet<OrderItem> OrderItems { get; set; }
      public DbSet<Address> Addresses { get; set; }
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Product>()
        .Property(p => p.Price)
        .HasPrecision(18, 2);
        modelBuilder.Entity<Order>()
    .Property(o => o.TotalAmount)
    .HasPrecision(18, 2);

modelBuilder.Entity<OrderItem>()
    .Property(o => o.UnitPrice)
    .HasPrecision(18, 2);

    // Add sample categories
    modelBuilder.Entity<Category>().HasData(
        new Category
        {
            CategoryId = 1,
            Name = "Laptops",
            Description = "Laptops for work and study",
            IsActive = true
        },
        new Category
        {
            CategoryId = 2,
            Name = "Mobiles",
            Description = "Smartphones and mobile devices",
            IsActive = true
        },
        new Category
        {
            CategoryId = 3,
            Name = "Accessories",
            Description = "Computer and mobile accessories",
            IsActive = true
        },
        new Category
        {
            CategoryId = 4,
            Name = "Computers",
            Description = "Desktop computers and equipment",
            IsActive = true
        }
    );

    // Add sample products
    modelBuilder.Entity<Product>().HasData(
        new Product
        {
            ProductId = 1,
            Name = "HP Laptop",
            Description = "Reliable laptop for students and professionals",
            Price = 120000,
            StockQuantity = 10,
            CategoryId = 1,
            IsAvailable = true
        },
        new Product
        {
            ProductId = 2,
            Name = "Dell Laptop",
            Description = "Powerful laptop for everyday work",
            Price = 145000,
            StockQuantity = 8,
            CategoryId = 1,
            IsAvailable = true
        },
        new Product
        {
            ProductId = 3,
            Name = "Samsung Smartphone",
            Description = "Modern smartphone with useful features",
            Price = 65000,
            StockQuantity = 15,
            CategoryId = 2,
            IsAvailable = true
        },
        new Product
        {
            ProductId = 4,
            Name = "Wireless Headphones",
            Description = "Wireless headphones for music and calls",
            Price = 5000,
            StockQuantity = 20,
            CategoryId = 3,
            IsAvailable = true
        },
        new Product
        {
            ProductId = 5,
            Name = "Gaming Keyboard",
            Description = "Keyboard for gaming and everyday use",
            Price = 7500,
            StockQuantity = 12,
            CategoryId = 3,
            IsAvailable = true
        },
        new Product
        {
            ProductId = 6,
            Name = "Desktop Computer",
            Description = "Desktop computer for home and office",
            Price = 180000,
            StockQuantity = 5,
            CategoryId = 4,
            IsAvailable = true
        }
    );
}

    }
    
}
