namespace VetClinic.Models;

public static class PetStore
{
    private static readonly List<Pet> _items = new()
    {
        new() { Id = 1, Name = "Барсик", OwnerName = "Коваленко Олена", Species = "Кіт", BirthDate = new DateTime(2023, 5, 14), Weight = 4.50m },
        new() { Id = 2, Name = "Рекс", OwnerName = "Бондаренко Ігор", Species = "Собака", BirthDate = new DateTime(2021, 9, 3), Weight = 18.20m },
        new() { Id = 3, Name = "Кеша", OwnerName = "Шевченко Марія", Species = "Папуга", BirthDate = new DateTime(2026, 6, 20), Weight = 0.12m },
        new() { Id = 4, Name = "Сніжок", OwnerName = "Мельник Андрій", Species = "Кролик", BirthDate = new DateTime(2024, 2, 11), Weight = 1.85m },
        new() { Id = 5, Name = "Луна", OwnerName = "Ткаченко Ірина", Species = "Кішка", BirthDate = new DateTime(2026, 8, 5), Weight = 1.40m },
        new() { Id = 6, Name = "Бім", OwnerName = "Савченко Олег", Species = "Собака", BirthDate = new DateTime(2022, 11, 28), Weight = 9.75m }
    };

    public static IReadOnlyList<Pet> GetAll() => _items;

    public static Pet? Find(int id) => _items.FirstOrDefault(p => p.Id == id);

    public static void Add(Pet pet)
    {
        pet.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;
        _items.Add(pet);
    }

    public static bool Remove(int id) => _items.RemoveAll(p => p.Id == id) > 0;
}