// Модуль 3: Entity Framework Core DbContext

using Microsoft.EntityFrameworkCore;
using MyFirstApi.Models;

namespace MyFirstApi.Data
{
    /// <summary>
    /// Контекст базы данных - связывает классы C# с таблицами БД
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Таблица Products
        public DbSet<Product> Products { get; set; }

        // Настройка моделей (опционально)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка таблицы Products
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            });

            // Начальные данные (Seeding)
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1200.00m, Stock = 15 },
                new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 25.50m, Stock = 100 },
                new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m, Stock = 50 }
            );
        }
    }
}
