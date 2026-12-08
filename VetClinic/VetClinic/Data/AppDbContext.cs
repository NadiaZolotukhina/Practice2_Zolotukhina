using Microsoft.EntityFrameworkCore; // Базові класи EF Core (DbContext, DbSet, ModelBuilder)
using VetClinic.Models; // Моделі Owner і Pet

namespace VetClinic.Data;

public class AppDbContext : DbContext
{
    // Налаштування підключення приходять сюди з Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Owner> Owners => Set<Owner>(); // Таблиця власників у БД
    public DbSet<Pet> Pets => Set<Pet>(); // Таблиця пацієнтів у БД

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Унікальний індекс: в одного власника не може бути двох тварин з однаковою кличкою
        modelBuilder.Entity<Pet>()
            .HasIndex(p => new { p.Name, p.OwnerId })
            .IsUnique();

        // Зв'язок «один власник — багато тварин» і заборона видалення власника з тваринами
        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Owner) // У тварини один власник
            .WithMany(o => o.Pets) // У власника багато тварин
            .HasForeignKey(p => p.OwnerId) // Зв'язок через стовпець OwnerId
            .OnDelete(DeleteBehavior.Restrict); // Не давати видалити власника, поки є тварини

        // Початкові дані: 3 власники (Id задаємо вручну — вимога HasData)
        modelBuilder.Entity<Owner>().HasData(
            new Owner { Id = 1, FullName = "Коваленко Олена", Phone = "+380671112233", Address = "м. Конотоп, вул. Миру, 12" },
            new Owner { Id = 2, FullName = "Бондаренко Ігор", Phone = "+380502223344", Address = "м. Конотоп, вул. Соборна, 5" },
            new Owner { Id = 3, FullName = "Шевченко Марія", Phone = "+380933334455", Address = "м. Конотоп, просп. Червоної Калини, 18" }
        );

        // Початкові дані: 10 пацієнтів (сталі дати, без DateTime.Now / DateTime.Today)
        modelBuilder.Entity<Pet>().HasData(
            new Pet { Id = 1, Name = "Барсик", Species = "Кіт", BirthDate = new DateTime(2023, 5, 14), Weight = 4.50m, OwnerId = 1 },
            new Pet { Id = 2, Name = "Рекс", Species = "Собака", BirthDate = new DateTime(2021, 9, 3), Weight = 18.20m, OwnerId = 2 },
            new Pet { Id = 3, Name = "Кеша", Species = "Папуга", BirthDate = new DateTime(2026, 6, 20), Weight = 0.12m, OwnerId = 3 },
            new Pet { Id = 4, Name = "Сніжок", Species = "Кролик", BirthDate = new DateTime(2024, 2, 11), Weight = 1.85m, OwnerId = 1 },
            new Pet { Id = 5, Name = "Луна", Species = "Кішка", BirthDate = new DateTime(2026, 8, 5), Weight = 1.40m, OwnerId = 2 },
            new Pet { Id = 6, Name = "Бім", Species = "Собака", BirthDate = new DateTime(2022, 11, 28), Weight = 9.75m, OwnerId = 3 },
            new Pet { Id = 7, Name = "Буся", Species = "Хом'як", BirthDate = new DateTime(2026, 7, 10), Weight = 0.08m, OwnerId = 1 },
            new Pet { Id = 8, Name = "Джек", Species = "Собака", BirthDate = new DateTime(2020, 4, 19), Weight = 24.00m, OwnerId = 2 },
            new Pet { Id = 9, Name = "Міла", Species = "Кішка", BirthDate = new DateTime(2024, 10, 1), Weight = 3.60m, OwnerId = 3 },
            new Pet { Id = 10, Name = "Том", Species = "Кіт", BirthDate = new DateTime(2023, 1, 25), Weight = 5.10m, OwnerId = 1 }
        );
    }
}