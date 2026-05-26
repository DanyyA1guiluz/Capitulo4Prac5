using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo419798864.Pages.Shared
{
    public class Empleado
    {
        public string Nombre { get; set; }

        public int Edad { get; set; }

        public string Email { get; set; }

        public string Direccion { get; set; }

        public string Telefono { get; set; }

        public string Departamento { get; set; }
    }

    public class CrearEmpleadosModel : PageModel
    {
        [BindProperty]
        public Empleado Empleado { get; set; }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
