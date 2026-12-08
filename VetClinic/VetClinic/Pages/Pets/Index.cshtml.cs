using Microsoft.AspNetCore.Mvc; // Для IActionResult
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.EntityFrameworkCore; // Для Include і ToListAsync
using VetClinic.Data; // Контекст AppDbContext
using VetClinic.Models; // Модель Pet

namespace VetClinic.Pages.Pets;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db; // Посилання на контекст БД

    // Отримуємо AppDbContext автоматично (його зареєстровано в Program.cs)
    public IndexModel(AppDbContext db) => _db = db;

    public List<Pet> Pets { get; private set; } = new(); // Список пацієнтів із БД

    public async Task OnGetAsync()
    {
        Pets = await _db.Pets
            .Include(p => p.Owner) // Підтягуємо дані власника (JOIN), інакше Owner буде null
            .OrderBy(p => p.Name) // Сортуємо за кличкою
            .ToListAsync(); // Виконуємо запит до БД
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var pet = await _db.Pets.FindAsync(id); // Шукаємо пацієнта за Id
        if (pet == null)
        {
            TempData["Message"] = "Пацієнта не знайдено.";
            return RedirectToPage();
        }

        _db.Pets.Remove(pet); // Позначаємо на видалення
        await _db.SaveChangesAsync(); // Виконуємо DELETE у базі
        TempData["Message"] = "Запис про пацієнта видалено.";
        return RedirectToPage();
    }
}