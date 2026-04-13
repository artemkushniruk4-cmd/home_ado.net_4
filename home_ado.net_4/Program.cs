using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShopAndAviationApp
{

    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<City> Cities { get; set; } = new();
    }

    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CountryId { get; set; }
        public Country Country { get; set; }
        public List<Shop> Shops { get; set; } = new();
        public List<Flight> Flights { get; set; } = new();
    }

    public class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int CityId { get; set; }
        public City City { get; set; }
        public List<Worker> Workers { get; set; } = new();
    }

    public class Worker
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int ShopId { get; set; }
        public Shop Shop { get; set; }
    }

    public class AirplaneType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public List<Airplane> Airplanes { get; set; } = new();
    }

    public class Airplane
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int AirplaneTypeId { get; set; }
        public AirplaneType AirplaneType { get; set; }
        public List<Flight> Flights { get; set; } = new();
    }

    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; }
        public int CityId { get; set; } 
        public City City { get; set; }
        public int AirplaneId { get; set; }
        public Airplane Airplane { get; set; }
    }


    public class AppDbContext : DbContext
    {
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<AirplaneType> AirplaneTypes { get; set; }
        public DbSet<Airplane> Airplanes { get; set; }
        public DbSet<Flight> Flights { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=FullProjectDB;Trusted_Connection=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country).WithMany(ct => ct.Cities).HasForeignKey(c => c.CountryId);

            modelBuilder.Entity<Shop>()
                .HasOne(s => s.City).WithMany(c => c.Shops).HasForeignKey(s => s.CityId);

            modelBuilder.Entity<Airplane>()
                .HasOne(a => a.AirplaneType).WithMany(at => at.Airplanes).HasForeignKey(a => a.AirplaneTypeId);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.City).WithMany(c => c.Flights).HasForeignKey(f => f.CityId);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Airplane).WithMany(a => a.Flights).HasForeignKey(f => f.AirplaneId);

            modelBuilder.Entity<Country>().HasData(new Country { Id = 1, Name = "Україна" });
            modelBuilder.Entity<City>().HasData(new City { Id = 1, Name = "Київ", CountryId = 1 });

            modelBuilder.Entity<AirplaneType>().HasData(new AirplaneType { Id = 1, TypeName = "Пасажирський" });
            modelBuilder.Entity<Airplane>().HasData(new Airplane { Id = 1, Model = "Boeing 737", AirplaneTypeId = 1 });

            modelBuilder.Entity<Shop>().HasData(new Shop { Id = 1, Name = "Авіа-Маркет", Address = "Термінал A", CityId = 1 });
            modelBuilder.Entity<Flight>().HasData(new Flight { Id = 1, FlightNumber = "PS101", CityId = 1, AirplaneId = 1 });
        }
    }

    // --- 3. ПРОГРАМА ---

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            using (var db = new AppDbContext())
            {
                // Перестворення бази для оновлення структури
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                Console.WriteLine("=== ДАНІ ПРО РЕЙСИ ТА ЛІТАКИ ===");
                var flights = db.Flights
                    .Include(f => f.City)
                    .Include(f => f.Airplane).ThenInclude(a => a.AirplaneType)
                    .ToList();

                foreach (var f in flights)
                {
                    Console.WriteLine($"Рейс: {f.FlightNumber} | Місто: {f.City.Name}");
                    Console.WriteLine($"Літак: {f.Airplane.Model} ({f.Airplane.AirplaneType.TypeName})");
                }

                Console.WriteLine("\n=== ДАНІ ПРО МАГАЗИНИ ===");
                var shops = db.Shops.Include(s => s.City).ToList();
                foreach (var s in shops)
                {
                    Console.WriteLine($"Магазин: {s.Name} у місті {s.City.Name}");
                }
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
