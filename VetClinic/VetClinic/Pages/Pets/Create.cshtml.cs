using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VetClinic.Models;

namespace VetClinic.Pages.Pets;

public class CreateModel : PageModel
{
    [BindProperty]
    public Pet Pet { get; set; } = new()
    {
        BirthDate = DateTime.Today.AddMonths(-6),
        Weight = 1.00m
    };

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Pet.BirthDate.Date > DateTime.Today)
        {
            ModelState.AddModelError("Pet.BirthDate", "Дата народження не може бути в майбутньому.");
        }

        // Тимчасово вимкнено до Дня 7, бо OwnerName замінили на OwnerId
        // bool duplicateExists = PetStore.GetAll().Any(p =>
        //     p.Name.Trim().Equals(Pet.Name.Trim(), StringComparison.OrdinalIgnoreCase) &&
        //     p.OwnerName.Trim().Equals(Pet.OwnerName.Trim(), StringComparison.OrdinalIgnoreCase));
        //
        // if (duplicateExists)
        // {
        //     ModelState.AddModelError(string.Empty,
        //         $"Пацієнт «{Pet.Name.Trim()}» у власника {Pet.OwnerName.Trim()} уже зареєстрований.");
        // }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Pet.Name = Pet.Name.Trim(); // Прибираємо зайві пробіли з клички
        // Pet.OwnerName = Pet.OwnerName.Trim(); // Тимчасово вимкнено до Дня 7
        Pet.Species = Pet.Species.Trim(); // Прибираємо зайві пробіли з виду

        PetStore.Add(Pet);
        TempData["Message"] = $"Пацієнта «{Pet.Name}» ({Pet.Species}) успішно додано.";
        return RedirectToPage("Index");
    }
}