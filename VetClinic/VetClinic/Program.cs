using Microsoft.EntityFrameworkCore; // Для UseSqlServer
using VetClinic.Data; // Для AppDbContext

// Створюємо будівельник вебзастосунку (завантажує конфігурацію, логування та сервер Kestrel)
var builder = WebApplication.CreateBuilder(args);

// Реєструємо сервіси Razor Pages у контейнері залежностей
builder.Services.AddRazorPages();

// Реєструємо контекст БД (один екземпляр на HTTP-запит)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Будуємо екземпляр вебзастосунку на основі налаштованих сервісів
var app = builder.Build();

// Власний компонент middleware для вимірювання часу обробки та журналювання запитів
app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew(); // Запускаємо таймер
    await next(context); // Передаємо запит далі по конвеєру
    sw.Stop(); // Зупиняємо таймер після формування відповіді
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method, context.Request.Path,
        context.Response.StatusCode, sw.ElapsedMilliseconds); // Записуємо результат у журнал
});

// Налаштовуємо обробку помилок та безпеку для виробничого середовища (Production)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error"); // Перенаправляємо на сторінку помилки
    app.UseHsts(); // Вмикаємо заголовок суворої безпеки HTTPS
}

// Автоматично перенаправляємо HTTP-запити на захищений протокол HTTPS
app.UseHttpsRedirection();

// Дозволяємо віддавати статичні файли (CSS, JS, зображення) з папки wwwroot
app.UseStaticFiles();

// Вмикаємо маршрутизацію для визначення кінцевої точки за URL
app.UseRouting();

// Вмикаємо перевірку прав доступу (авторизацію)
app.UseAuthorization();

// Підключаємо маршрути для всіх сторінок Razor із папки Pages
app.MapRazorPages();

// Тестова мінімальна кінцева точка без сторінки для перевірки працездатності
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// Запускаємо вебсервер Kestrel і починаємо приймати запити
app.Run();