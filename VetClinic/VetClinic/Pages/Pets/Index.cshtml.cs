using Microsoft.AspNetCore.Mvc; // Для [BindProperty]
using Microsoft.AspNetCore.Mvc.RazorPages; // Базовий клас PageModel
using Microsoft.AspNetCore.Mvc.Rendering; // Для випадаючих списків SelectList
using Microsoft.EntityFrameworkCore; // Для Include, AsNoTracking, ToListAsync
using VetClinic.Data; // Контекст бази даних AppDbContext
using VetClinic.Models; // Моделі Pet, Owner та клас PaginatedList

namespace VetClinic.Pages.Pets;

public class IndexModel : PageModel
{
    private const int PageSize = 5; // Кількість записів на одній сторінці
    private readonly AppDbContext _context; // З'єднання з БД

    public IndexModel(AppDbContext context) => _context = context;

    // Параметри пошуку та фільтрації, що прив'язуються з рядка запиту (URL)
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; } // Пошук за кличкою або прізвищем власника

    [BindProperty(SupportsGet = true)]
    public int? OwnerId { get; set; } // Фільтр за власником

    [BindProperty(SupportsGet = true)]
    public string? Species { get; set; } // Фільтр за видом тварини

    // Параметри для збереження та перемикання напрямку сортування
    public string? CurrentSort { get; set; }
    public string NameSort { get; set; } = "";
    public string BirthDateSort { get; set; } = "";

    // Випадаючі списки для панелі фільтрів
    public SelectList OwnerOptions { get; set; } = default!;
    public SelectList SpeciesOptions { get; set; } = default!;

    // Список пацієнтів із підтримкою посторінкового виведення
    public PaginatedList<Pet> Pets { get; set; } = default!;

    public async Task OnGetAsync(string? sortOrder, int? pageIndex)
    {
        CurrentSort = sortOrder;
        // Перемикаємо напрямок сортування для кожного стовпця при повторному кліку
        NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        BirthDateSort = sortOrder == "birth" ? "birth_desc" : "birth";

        // Заповнюємо список власників для фільтра
        OwnerOptions = new SelectList(
            await _context.Owners.AsNoTracking().OrderBy(o => o.FullName).ToListAsync(),
            "Id",
            "FullName");

        // Формуємо список унікальних видів тварин із бази для додаткового фільтра
        var speciesList = await _context.Pets.AsNoTracking()
            .Select(p => p.Species)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();
        SpeciesOptions = new SelectList(speciesList);

        // Починаємо поетапну побудову запиту IQueryable (SQL ще не виконується)
        IQueryable<Pet> query = _context.Pets
            .Include(p => p.Owner)
            .AsNoTracking();

        // 1. Пошук за кличкою тварини АБО прізвищем/ім'ям власника
        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            query = query.Where(p => p.Name.Contains(SearchString)
                                  || (p.Owner != null && p.Owner.FullName.Contains(SearchString)));
        }

        // 2. Фільтр за пов'язаною сутністю (власником)
        if (OwnerId.HasValue)
        {
            query = query.Where(p => p.OwnerId == OwnerId);
        }

        // 3. Додатковий фільтр за видом тварини
        if (!string.IsNullOrWhiteSpace(Species))
        {
            query = query.Where(p => p.Species == Species);
        }

        // 4. Сортування за кличкою або датою народження (обов'язкове перед Skip/Take)
        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(p => p.Name),
            "birth" => query.OrderBy(p => p.BirthDate),
            "birth_desc" => query.OrderByDescending(p => p.BirthDate),
            _ => query.OrderBy(p => p.Name) // За замовчуванням — за кличкою А-Я
        };

        // Матеріалізуємо запит із пагінацією (виконуються COUNT та SELECT з OFFSET/FETCH)
        Pets = await PaginatedList<Pet>.CreateAsync(query, pageIndex ?? 1, PageSize);
    }
}