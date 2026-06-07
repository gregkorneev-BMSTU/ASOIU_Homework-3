using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.Data;

/// <summary>
/// Контекст базы данных приложения.
/// </summary>
// AppDbContext наследуется от DbContext — это пример наследования в ООП.
// Базовый класс EF Core предоставляет работу с подключением, запросами и сохранением.
public class AppDbContext : DbContext
{
    /// <summary>
    /// Набор авиакомпаний.
    /// </summary>
    // DbSet<T> — обобщённый тип EF Core. Здесь T = Airline, поэтому свойство
    // представляет таблицу Airlines и позволяет выполнять запросы к авиакомпаниям.
    public DbSet<Airline> Airlines { get; set; }

    /// <summary>
    /// Набор рейсов.
    /// </summary>
    // Здесь T = Flight: DbSet<Flight> соответствует таблице Flights.
    public DbSet<Flight> Flights { get; set; }

    /// <summary>
    /// Настраивает подключение к SQLite.
    /// </summary>
    /// <param name="optionsBuilder">Построитель параметров контекста.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Провайдер SQLite хранит данные проекта в локальном файле app.db.
        optionsBuilder.UseSqlite("Data Source=app.db");
    }

    /// <summary>
    /// Настраивает модель данных Entity Framework Core.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Переопределённый метод OnModelCreating настраивает модель БД через Fluent API.
        // Лямбда airline => airline.Name указывает EF Core на настраиваемое свойство.
        modelBuilder.Entity<Airline>()
            .Property(airline => airline.Name)
            .IsRequired()
            .HasMaxLength(200);

        // Entity<T> — ещё один обобщённый API: здесь настраивается сущность Flight.
        modelBuilder.Entity<Flight>()
            .Property(flight => flight.Name)
            .IsRequired()
            .HasMaxLength(200);

        // HasOne + WithMany + HasForeignKey описывают связь один-ко-многим:
        // у Flight одна Airline, а у Airline коллекция Flights.
        modelBuilder.Entity<Flight>()
            .HasOne(flight => flight.Airline)
            .WithMany(airline => airline.Flights)
            .HasForeignKey(flight => flight.AirlineId)
            // Restrict запрещает каскадно удалять авиакомпанию вместе с её рейсами,
            // поэтому связанные данные нельзя потерять случайно.
            .OnDelete(DeleteBehavior.Restrict);
    }
}
