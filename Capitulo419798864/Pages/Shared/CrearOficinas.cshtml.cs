using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo419798864.Pages.Shared
{
    public class Oficina
    {
        public string Nombre { get; set; }

        public string Direccion { get; set; }

        public string Telefono { get; set; }
    }

    public class CrearOficinasModel : PageModel
    {
        [BindProperty]
        public Oficina Oficina { get; set; }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            return Page();
        }
    }
}