using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.EntityFrameworkCore; // Для ToListAsync
using VetClinic.Data; // Контекст AppDbContext

namespace VetClinic.Pages.Owners;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db; // Контекст БД

    public IndexModel(AppDbContext db) => _db = db;

    // Один рядок таблиці: дані власника + кількість його тварин
    public record OwnerRow(int Id, string FullName, string Phone, string Address, int PetCount);

    public List<OwnerRow> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Rows = await _db.Owners
            .OrderBy(o => o.FullName) // Сортуємо за ПІБ
            .Select(o => new OwnerRow(o.Id, o.FullName, o.Phone, o.Address, o.Pets.Count)) // SQL рахує COUNT(*)
            .ToListAsync();
    }
}