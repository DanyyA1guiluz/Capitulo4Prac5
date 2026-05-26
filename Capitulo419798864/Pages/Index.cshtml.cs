using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo419798864.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public void OnGet()
        {
            NombreVisitante = "Daniel Aguiluz";
        }
    }
}
