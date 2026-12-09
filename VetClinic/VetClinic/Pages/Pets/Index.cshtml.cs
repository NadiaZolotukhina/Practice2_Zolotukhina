using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.EntityFrameworkCore; // Для Include і ToListAsync
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Модель Pet

namespace VetClinic.Pages.Pets;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context; // З'єднання з БД

    // Отримуємо контекст БД через впровадження залежностей (DI)
    public IndexModel(AppDbContext context) => _context = context;

    // Перейменовано зі згенерованого Pet на множину Pets за вимогами рівня 2
    public IList<Pet> Pets { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Pets = await _context.Pets
            .Include(p => p.Owner) // Підтягуємо пов'язаного власника (JOIN), щоб вивести FullName
            .OrderBy(p => p.Name) // Сортуємо пацієнтів за кличкою
            .ToListAsync(); // Асинхронно завантажуємо список із БД
    }
}