using Microsoft.AspNetCore.Mvc; // Для IActionResult і [BindProperty]
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.AspNetCore.Mvc.Rendering; // Для випадаючого списку SelectList
using Microsoft.EntityFrameworkCore; // Для EntityState, FirstOrDefaultAsync, AnyAsync
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Модель Pet

namespace VetClinic.Pages.Pets;

public class EditModel : PageModel
{
    private readonly AppDbContext _context; // З'єднання з БД

    public EditModel(AppDbContext context) => _context = context;

    [BindProperty] // Отримуємо відредаговані дані пацієнта з форми
    public Pet Pet { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound(); // Якщо id не передано — 404

        var pet = await _context.Pets.FirstOrDefaultAsync(m => m.Id == id); // Шукаємо запис у БД
        if (pet == null) return NotFound();

        Pet = pet;
        // Формуємо список власників: зберігаємо Id, показуємо ПІБ (FullName)
        ViewData["OwnerId"] = new SelectList(_context.Owners, "Id", "FullName");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) // Перевіряємо валідацію полів
        {
            ViewData["OwnerId"] = new SelectList(_context.Owners, "Id", "FullName", Pet.OwnerId);
            return Page();
        }

        // Позначаємо отриманий із форми об'єкт як змінений для генерації SQL UPDATE
        _context.Attach(Pet).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync(); // Зберігаємо зміни в БД
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Pets.AnyAsync(e => e.Id == Pet.Id))
                return NotFound();
            throw;
        }

        TempData["Message"] = $"Дані пацієнта «{Pet.Name}» оновлено.";
        return RedirectToPage("./Index"); // Шаблон Post-Redirect-Get
    }
}