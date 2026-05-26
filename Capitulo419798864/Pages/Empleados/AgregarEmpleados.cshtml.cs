using Capitulo419798864.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo419798864.Pages.Empleados
{
    public class AgregarEmpleadosModel : PageModel
    {
        [BindProperty]
        public Empleado Empleado { get; set; } = new Empleado();

        public IActionResult OnPost()
        {
            return RedirectToPage("/Empleados/Index", new
            {
                Empleado.Nombre,
                Empleado.Edad,
                Empleado.Email
            });
        }
    }
}
