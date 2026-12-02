using Microsoft.AspNetCore.Mvc.RazorPages;

namespace VetClinic.Pages.Pets
{
    public class ArchiveModel : PageModel
    {
        public int Year { get; private set; }

        public void OnGet(int year)
        {
            Year = year;
        }
    }
}
