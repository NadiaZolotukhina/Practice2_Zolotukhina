using Microsoft.AspNetCore.Mvc.RazorPages;

namespace VetClinic.Pages
{
    public class TestErrorModel : PageModel
    {
        public void OnGet()
        {
            throw new Exception("Тест");
        }
    }
}
