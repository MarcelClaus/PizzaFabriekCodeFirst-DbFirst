using Microsoft.EntityFrameworkCore;
using PizzaEfCodeFirst.Models;

namespace PizzaEfCodeFirst.Data
{
    public class PizzaContext : DbContext
    {
        public DbSet<Pizza> Pizzas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=PizzafabriekCF;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fluent API
            modelBuilder.Entity<Pizza>(entity =>
            {
                entity.Property(p => p.PizzaNaam).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Verkoopprijs).HasPrecision(6, 2);
                entity.Property(p => p.Beschrijving).HasMaxLength(300);
            });

            // Seed data: alvast een paar rijen
            modelBuilder.Entity<Pizza>().HasData(
                new Pizza { PizzaId = 1, PizzaNaam = "Margherita", Verkoopprijs = 8.50m, Vegetarisch = true, Pikant = false },
                new Pizza { PizzaId = 2, PizzaNaam = "Pepperoni", Verkoopprijs = 11.00m, Vegetarisch = false, Pikant = true },
                new Pizza { PizzaId = 3, PizzaNaam = "Funghi", Verkoopprijs = 9.50m, Vegetarisch = true, Pikant = false }
            );
        }
    }

}
