using Microsoft.AspNetCore.Mvc; // Для IActionResult
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.EntityFrameworkCore; // Для Include і FirstOrDefaultAsync
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Модель Pet

namespace VetClinic.Pages.Pets;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context; // З'єднання з БД

    public DetailsModel(AppDbContext context) => _context = context;

    public Pet Pet { get; set; } = default!; // Обраний пацієнт для перегляду

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound(); // Якщо id не передано — 404

        var pet = await _context.Pets
            .Include(m => m.Owner) // Підтягуємо дані власника (FullName)
            .FirstOrDefaultAsync(m => m.Id == id); // Шукаємо запис за Id

        if (pet == null) return NotFound();

        Pet = pet;
        return Page();
    }
}