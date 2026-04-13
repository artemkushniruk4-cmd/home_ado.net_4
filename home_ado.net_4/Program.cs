
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;


public class Country { public int Id { get; set; } public string Name { get; set; } public List<City> Cities { get; set; } = new(); }
public class City { public int Id { get; set; } public string Name { get; set; } public int CountryId { get; set; } public Country Country { get; set; } public List<Shop> Shops { get; set; } = new(); }
public class Shop { public int Id { get; set; } public string Name { get; set; } public string Address { get; set; } public int CityId { get; set; } public City City { get; set; } public int? ParkingArea { get; set; } public List<Worker> Workers { get; set; } = new(); }
public class Position { public int Id { get; set; } public string Name { get; set; } public List<Worker> Workers { get; set; } = new(); }
public class Worker { public int Id { get; set; } public string Name { get; set; } public string Surname { get; set; } public decimal Salary { get; set; } public string Email { get; set; } public string PhoneNumber { get; set; } public int PositionId { get; set; } public Position Position { get; set; } public int ShopId { get; set; } public Shop Shop { get; set; } }
public class Category { public int Id { get; set; } public string Name { get; set; } public List<Product> Products { get; set; } = new(); }
public class Product { public int Id { get; set; } public string Name { get; set; } public decimal Price { get; set; } public float Discount { get; set; } public int? CategoryId { get; set; } public Category Category { get; set; } public int Quantity { get; set; } public bool IsInStock { get; set; } }


public class ShopDbContext : DbContext
{
    public DbSet<Shop> Shops { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ShopFluentDB;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //  (Завдання 1)
        modelBuilder.Entity<City>().HasOne(c => c.Country).WithMany(ct => ct.Cities).HasForeignKey(c => c.CountryId);
        modelBuilder.Entity<Shop>().HasOne(s => s.City).WithMany(c => c.Shops).HasForeignKey(s => s.CityId);
        modelBuilder.Entity<Worker>().HasOne(w => w.Position).WithMany(p => p.Workers).HasForeignKey(w => w.PositionId);
        modelBuilder.Entity<Worker>().HasOne(w => w.Shop).WithMany(s => s.Workers).HasForeignKey(w => w.ShopId);
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);

        modelBuilder.Entity<Shop>().Property(s => s.Name).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Worker>().Property(w => w.Salary).HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Country>().HasData(new Country { Id = 1, Name = "Україна" });
        modelBuilder.Entity<City>().HasData(new City { Id = 1, Name = "Рівне", CountryId = 1 });
        modelBuilder.Entity<Position>().HasData(new Position { Id = 1, Name = "Директор" }, new Position { Id = 2, Name = "Продавець" });
        modelBuilder.Entity<Category>().HasData(new Category { Id = 1, Name = "Продукти" });
        modelBuilder.Entity<Shop>().HasData(new Shop { Id = 1, Name = "Еко-Маркет", Address = "вул. Соборна 5", CityId = 1 });
        modelBuilder.Entity<Worker>().HasData(new Worker { Id = 1, Name = "Олег", Surname = "Сидор", Salary = 20000, PositionId = 1, ShopId = 1, Email = "oleg@mail.com", PhoneNumber = "0671112233" });
        modelBuilder.Entity<Product>().HasData(new Product { Id = 1, Name = "Хліб", Price = 25, CategoryId = 1, Quantity = 10, IsInStock = true });
    }
}

// --- 3. ДОДАТОК ---
class Program
{
    static void Main()
    {
        using var db = new ShopDbContext();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        Console.WriteLine("=== СПИСОК МАГАЗИНІВ ТА ПРАЦІВНИКІВ ===");
        var shops = db.Shops.Include(s => s.City).Include(s => s.Workers).ThenInclude(w => w.Position).ToList();

        foreach (var s in shops)
        {
            Console.WriteLine($"\nМагазин: {s.Name} | Місто: {s.City.Name}");
            Console.WriteLine("Працівники:");
            foreach (var w in s.Workers)
                Console.WriteLine($" - {w.Name} {w.Surname} (Посада: {w.Position.Name})");
        }

        Console.WriteLine("\n=== ЗАГАЛЬНИЙ СПИСОК ТОВАРІВ ===");
        var products = db.Products.Include(p => p.Category).ToList();
        foreach (var p in products)
            Console.WriteLine($"Товар: {p.Name} | Категорія: {p.Category?.Name} | Ціна: {p.Price} грн");
    }
}
