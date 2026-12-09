using Microsoft.AspNetCore.Mvc; // Для IActionResult і [BindProperty]
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.AspNetCore.Mvc.Rendering; // Для випадаючого списку SelectList
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Модель Pet

namespace VetClinic.Pages.Pets;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context; // З'єднання з БД

    public CreateModel(AppDbContext context) => _context = context;

    [BindProperty] // Автоматично заповнює властивість даними з форми при POST
    public Pet Pet { get; set; } = default!;

    public IActionResult OnGet()
    {
        // Формуємо список власників: зберігаємо Id, а показуємо ПІБ (FullName)
        ViewData["OwnerId"] = new SelectList(_context.Owners, "Id", "FullName");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Перевіряємо атрибути валідації ([Required], [Range], [RegularExpression])
        if (!ModelState.IsValid)
        {
            // При помилці повторно заповнюємо випадаючий список власників
            ViewData["OwnerId"] = new SelectList(_context.Owners, "Id", "FullName", Pet.OwnerId);
            return Page();
        }

        _context.Pets.Add(Pet); // Додаємо нового пацієнта до контексту
        await _context.SaveChangesAsync(); // Зберігаємо запис у SQL Server (INSERT)

        // Записуємо повідомлення, яке відобразиться у _Layout.cshtml після редіректу
        TempData["Message"] = $"Пацієнта «{Pet.Name}» успішно додано.";
        return RedirectToPage("./Index"); // Шаблон Post-Redirect-Get
    }
}