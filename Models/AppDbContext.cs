using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;

namespace WpfEfCoreSimpleApp_NET8.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "sample.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(e =>
            {
                e.HasKey(x => x.CustomerId);
                e.Property(x => x.Name).HasMaxLength(60).IsRequired();
                e.Property(x => x.City).HasMaxLength(40);
                e.Property(x => x.Phone).HasMaxLength(24);
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.HasKey(x => x.OrderId);
                e.Property(x => x.Amount).HasColumnType("decimal(10,2)");
                e.HasOne(x => x.Customer)
                  .WithMany(x => x.Orders)
                  .HasForeignKey(x => x.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }

    public static class Seeder
    {
        public static void SeedIfEmpty(this AppDbContext db)
        {
            if (!db.Customers.Any())
            {
                var m1 = new Customer { Name = "Alfreds Futterkiste", City = "Berlin", Phone = "030-0074321" };
                var m2 = new Customer { Name = "Ana Trujillo Emparedados y helados", City = "México D.F.", Phone = "(5) 555-4729" };
                var m3 = new Customer { Name = "Around the Horn", City = "London", Phone = "(171) 555-7788" };

                db.Customers.AddRange(m1, m2, m3);
                db.SaveChanges();

                db.Orders.AddRange(
                    new Order { CustomerId = m1.CustomerId, OrderDate = DateTime.Today.AddDays(-10), Amount = 125.50m },
                    new Order { CustomerId = m1.CustomerId, OrderDate = DateTime.Today.AddDays(-5), Amount = 75.00m },
                    new Order { CustomerId = m2.CustomerId, OrderDate = DateTime.Today.AddDays(-2), Amount = 220.00m }
                );
                db.SaveChanges();
            }
        }
    }
}
