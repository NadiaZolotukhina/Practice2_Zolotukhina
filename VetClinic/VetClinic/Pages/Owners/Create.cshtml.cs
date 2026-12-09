using Microsoft.AspNetCore.Mvc; // Для IActionResult і [BindProperty]
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Модель Owner

namespace VetClinic.Pages.Owners;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context; // З'єднання з БД

    public CreateModel(AppDbContext context) => _context = context;

    [BindProperty] // Отримуємо дані нового власника з форми
    public Owner Owner { get; set; } = default!;

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) // Перевіряємо атрибути [Required] і [StringLength]
            return Page();

        _context.Owners.Add(Owner); // Додаємо власника в контекст
        await _context.SaveChangesAsync(); // Зберігаємо в таблицю Owners (SQL INSERT)

        TempData["Message"] = $"Власника «{Owner.FullName}» успішно додано.";
        return RedirectToPage("./Index"); // Повертаємося до списку власників
    }
}