using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VetClinic.Models;

namespace VetClinic.Pages.Pets;

public class DetailsModel : PageModel
{
    public Pet Pet { get; private set; } = default!;

    public IActionResult OnGet(int id)
    {
        var pet = PetStore.Find(id);
        if (pet == null) return NotFound();

        Pet = pet;
        return Page();
    }
}