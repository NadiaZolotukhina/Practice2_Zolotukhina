using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VetClinic.Models;

namespace VetClinic.Pages.Pets;

public class IndexModel : PageModel
{
    public IReadOnlyList<Pet> Pets { get; private set; } = Array.Empty<Pet>();

    public void OnGet()
    {
        Pets = PetStore.GetAll();
    }

    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = PetStore.Remove(id)
            ? "Запис про пацієнта видалено."
            : "Пацієнта не знайдено.";
        return RedirectToPage();
    }
}