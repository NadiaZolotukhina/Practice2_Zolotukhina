using Microsoft.AspNetCore.Mvc; // Для IActionResult і [BindProperty]
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.EntityFrameworkCore; // Для Include, FirstOrDefaultAsync, FindAsync
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Модель Pet

namespace VetClinic.Pages.Pets;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context; // З'єднання з БД

    public DeleteModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Pet Pet { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var pet = await _context.Pets
            .Include(m => m.Owner) // Підтягуємо ПІБ власника для сторінки підтвердження
            .FirstOrDefaultAsync(m => m.Id == id);

        if (pet == null) return NotFound();

        Pet = pet;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();

        var pet = await _context.Pets.FindAsync(id); // Шукаємо запис за первинним ключем
        if (pet != null)
        {
            Pet = pet;
            _context.Pets.Remove(Pet); // Позначаємо запис на видалення
            await _context.SaveChangesAsync(); // Виконуємо SQL DELETE у базі
            TempData["Message"] = $"Запис про пацієнта «{Pet.Name}» видалено.";
        }

        return RedirectToPage("./Index"); // Шаблон Post-Redirect-Get
    }
}