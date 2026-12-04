using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VetClinic.Models;

namespace VetClinic.Pages.Pets;

public class CreateModel : PageModel
{
    [BindProperty]
    public Pet Pet { get; set; } = new() { BirthDate = DateTime.Today.AddMonths(-6) };

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(Pet.Name))
        {
            ModelState.AddModelError("Pet.Name", "Вкажіть кличку тварини.");
        }

        if (string.IsNullOrWhiteSpace(Pet.OwnerName))
        {
            ModelState.AddModelError("Pet.OwnerName", "Вкажіть власника.");
        }

        if (Pet.Weight <= 0)
        {
            ModelState.AddModelError("Pet.Weight", "Вага тварини повинна бути більшою за 0.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        PetStore.Add(Pet);
        TempData["Message"] = $"Пацієнта «{Pet.Name}» ({Pet.Species}) успішно додано.";
        return RedirectToPage("Index");
    }
}