using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new UserConfig());
        modelBuilder.ApplyConfiguration(new CategoryConfig());
        modelBuilder.ApplyConfiguration(new ProductConfig());
        modelBuilder.ApplyConfiguration(new CartItemConfig());
        modelBuilder.ApplyConfiguration(new OrderConfig());
        modelBuilder.ApplyConfiguration(new OrderItemConfig());

        modelBuilder.Entity<Category>().HasData(
      new Category { Id = 1, Name = "موبایل و تبلت", Description = "گوشی‌های هوشمند و تبلت", ImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Mobile" },
      new Category { Id = 2, Name = "لپ‌تاپ و کامپیوتر", Description = "لپ‌تاپ، کامپیوتر و قطعات", ImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Laptop" },
      new Category { Id = 3, Name = "لوازم الکترونیکی", Description = "هدفون، اسپیکر، ساعت هوشمند", ImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Electronics" },
      new Category { Id = 4, Name = "کتاب و لوازم تحریر", Description = "کتاب‌های آموزشی و لوازم نوشت‌افزار", ImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Books" },
      new Category { Id = 5, Name = "پوشاک", Description = "لباس، کفش و اکسسوری", ImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Clothing" }
  );

        modelBuilder.Entity<User>().HasData(
           new User
           {
               Id = 1,
               Username = "admin",
               Email = "admin@example.com",
               PasswordHash = "AQAAAAIAAYagAAAAECSRbmBrLxHcJk/NtWeq/PXjgd/auB+cLxTp04mB54gF5d9okA0VzkZ+K4Z/h2AJ3g==",
               FullName = "مدیر سیستم",
               Address = "تهران، میدان آزادی",
               Balance = 50_000_000
           },
           new User
           {
               Id = 2,
               Username = "user1",
               Email = "user1@example.com",
               PasswordHash = "AQAAAAIAAYagAAAAECSRbmBrLxHcJk/NtWeq/PXjgd/auB+cLxTp04mB54gF5d9okA0VzkZ+K4Z/h2AJ3g==",
               FullName = "علی محمدی",
               Address = "مشهد، بلوار وکیل‌آباد",
               Balance = 10_000_000
           },
           new User
           {
               Id = 3,
               Username = "user2",
               Email = "user2@example.com",
               PasswordHash = "AQAAAAIAAYagAAAAECSRbmBrLxHcJk/NtWeq/PXjgd/auB+cLxTp04mB54gF5d9okA0VzkZ+K4Z/h2AJ3g==",
               FullName = "فاطمه احمدی",
               Address = "اصفهان، خیابان چهارباغ",
               Balance = 5_000_000
           }
       );
        modelBuilder.Entity<Product>().HasData(
        new Product { Id = 1, Name = "گوشی سامسونگ Galaxy S23", Price = 35_000_000, Stock = 50, MainImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Samsung+S23", CategoryId = 1 },
        new Product { Id = 2, Name = "گوشی آیفون 14", Price = 45_000_000, Stock = 30, MainImageUrl = "https://placehold.co/600x400/000000/ffffff?text=iPhone+14", CategoryId = 1 },
        new Product { Id = 3, Name = "گوشی شیائومی Redmi Note 12", Price = 12_000_000, Stock = 100, MainImageUrl = "https://placehold.co/600x400/ff6b00/ffffff?text=Xiaomi+Note+12", CategoryId = 1 },
        new Product { Id = 4, Name = "لپ‌تاپ ایسوس ویووبوک", Price = 25_000_000, Stock = 20, MainImageUrl = "https://placehold.co/600x400/3d5a80/ffffff?text=Asus+Vivobook", CategoryId = 2 },
        new Product { Id = 5, Name = "لپ‌تاپ اپل مک‌بوک پرو", Price = 75_000_000, Stock = 10, MainImageUrl = "https://placehold.co/600x400/000000/ffffff?text=MacBook+Pro", CategoryId = 2 },
        new Product { Id = 6, Name = "هدفون بی‌سیم سامسونگ", Price = 3_500_000, Stock = 150, MainImageUrl = "https://placehold.co/600x400/14213d/ffffff?text=Samsung+Headphone", CategoryId = 3 },
        new Product { Id = 7, Name = "ساعت هوشمند اپل واچ", Price = 18_000_000, Stock = 25, MainImageUrl = "https://placehold.co/600x400/000000/ffffff?text=Apple+Watch", CategoryId = 3 },
        new Product { Id = 8, Name = "کتاب طراحی وب پیشرفته", Price = 250_000, Stock = 200, MainImageUrl = "https://placehold.co/600x400/2a9d8f/ffffff?text=Web+Design+Book", CategoryId = 4 },
        new Product { Id = 9, Name = "کتاب آموزش ASP.NET Core", Price = 300_000, Stock = 150, MainImageUrl = "https://placehold.co/600x400/512da8/ffffff?text=ASP.NET+Book", CategoryId = 4 },
        new Product { Id = 10, Name = "تی‌شرت مردانه طرح دار", Price = 400_000, Stock = 300, MainImageUrl = "https://placehold.co/600x400/e76f51/ffffff?text=Men+T-Shirt", CategoryId = 5 }
    );
    }
}



