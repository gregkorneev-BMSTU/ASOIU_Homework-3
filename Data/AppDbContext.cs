using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Data;

/// <summary>
/// Контекст базы данных приложения.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Набор авиакомпаний.
    /// </summary>
    public DbSet<Airline> Airlines { get; set; }

    /// <summary>
    /// Набор рейсов.
    /// </summary>
    public DbSet<Flight> Flights { get; set; }

    /// <summary>
    /// Настраивает подключение к SQLite.
    /// </summary>
    /// <param name="optionsBuilder">Построитель параметров контекста.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=app.db");
    }

    /// <summary>
    /// Настраивает модель данных Entity Framework Core.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airline>()
            .Property(airline => airline.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Flight>()
            .Property(flight => flight.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Flight>()
            .HasOne(flight => flight.Airline)
            .WithMany(airline => airline.Flights)
            .HasForeignKey(flight => flight.AirlineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
