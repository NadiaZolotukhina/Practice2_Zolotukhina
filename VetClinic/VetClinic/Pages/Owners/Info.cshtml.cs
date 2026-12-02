using Microsoft.AspNetCore.Mvc.RazorPages;

namespace VetClinic.Pages.Owners
{
    public class InfoModel : PageModel
    {
        public string? OwnerName { get; private set; }

        public void OnGet(string? name)
        {
            OwnerName = name;
        }
    }
}
