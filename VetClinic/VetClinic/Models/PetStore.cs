namespace VetClinic.Models;

public static class PetStore
{
    // Тимчасовий список у пам'яті, поки Details і Create не перейдуть на БД
    private static readonly List<Pet> _items = new()
    {
        new() { Id = 1, Name = "Барсик", OwnerId = 1, Species = "Кіт", BirthDate = new DateTime(2023, 5, 14), Weight = 4.50m },
        new() { Id = 2, Name = "Рекс", OwnerId = 2, Species = "Собака", BirthDate = new DateTime(2021, 9, 3), Weight = 18.20m },
        new() { Id = 3, Name = "Кеша", OwnerId = 3, Species = "Папуга", BirthDate = new DateTime(2026, 6, 20), Weight = 0.12m },
        new() { Id = 4, Name = "Сніжок", OwnerId = 1, Species = "Кролик", BirthDate = new DateTime(2024, 2, 11), Weight = 1.85m },
        new() { Id = 5, Name = "Луна", OwnerId = 2, Species = "Кішка", BirthDate = new DateTime(2026, 8, 5), Weight = 1.40m },
        new() { Id = 6, Name = "Бім", OwnerId = 3, Species = "Собака", BirthDate = new DateTime(2022, 11, 28), Weight = 9.75m }
    };

    public static IReadOnlyList<Pet> GetAll() => _items; // Повернути весь список

    public static Pet? Find(int id) => _items.FirstOrDefault(p => p.Id == id); // Знайти за Id

    public static void Add(Pet pet)
    {
        pet.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1; // Наступний вільний Id
        _items.Add(pet);
    }

    public static bool Remove(int id) => _items.RemoveAll(p => p.Id == id) > 0; // Видалити за Id
}