using Microsoft.EntityFrameworkCore; // Для CountAsync та ToListAsync

namespace VetClinic.Models;

// Узагальнений клас для посторінкового виведення будь-якого списку
public class PaginatedList<T> : List<T>
{
    public int PageIndex { get; }  // Номер поточної сторінки (починається з 1)
    public int TotalPages { get; } // Загальна кількість сторінок
    public int TotalCount { get; } // Загальна кількість знайдених записів

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        TotalCount = count;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize); // Округлюємо вгору (напр. 12 / 5 = 3 сторінки)
        AddRange(items); // Додаємо елементи поточної сторінки в сам список
    }

    public bool HasPreviousPage => PageIndex > 1; // Чи активна кнопка «Попередня»
    public bool HasNextPage => PageIndex < TotalPages; // Чи активна кнопка «Наступна»

    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = await source.CountAsync(); // Рахуємо загальну кількість записів у БД (SELECT COUNT)
        var items = await source
            .Skip((pageIndex - 1) * pageSize) // Пропускаємо записи попередніх сторінок (OFFSET)
            .Take(pageSize)                   // Беремо лише потрібну кількість записів (FETCH NEXT)
            .ToListAsync();                   // Виконуємо SQL-запит у базі

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}